using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 곡괭이 연쇄 채굴: 우클릭하면 일정 시간 동안 곡괭이질에 연쇄가 붙는다.
    /// 타격 범위 바깥으로 이어진 같은 종류의 벽을 가까운 물결부터 차례로 더 깬다.
    /// 업그레이드로 해금하며, 쿨타임은 효과가 끝난 뒤부터 돈다.
    /// </summary>
    public sealed class ChainMiningSkill : WeaponSkill
    {
        readonly ChainData _data;
        readonly Queue<List<int3>> _waves = new();
        float _next, _duration, _activeUntil, _readyAt;
        bool _wasActive;

        public ChainMiningSkill(SkillContext context, WeaponProfile weapon, ChainData data) : base(context, weapon) => _data = data;

        public override bool IsUnlocked => Bonus.Chain;
        public override float? GlowTime => Active ? TimeLeft : null;
        public override SkillGauge CreateGauge() => new ChainGauge(this);
        public override void OnSecondary() => Activate();
        public bool Active => Time.unscaledTime < _activeUntil;
        /// <summary>남은 지속시간의 비율 (1에서 0으로).</summary>
        public float Remaining { get; private set; } = 1f;
        /// <summary>남은 지속시간 (초).</summary>
        public float TimeLeft => Mathf.Max(0f, _activeUntil - Time.unscaledTime);

        /// <summary>우클릭: 버프를 켠다. 발동 중이거나 쿨타임이면 아무것도 하지 않는다.</summary>
        void Activate()
        {
            float now = Time.unscaledTime;
            if (now < _readyAt) return;

            _duration = Bonus.ChainDuration;
            _activeUntil = now + _duration;
            _readyAt = _activeUntil + Bonus.ChainCooldown;
            Remaining = 1f;
            _wasActive = true;
            Context.Fx.ChainStart();
        }

        /// <summary>곡괭이를 휘두를 때 부른다. 발동 중이면 타격 범위에 이어진 벽을 물결로 예약한다.</summary>
        public override void OnSwing(in SwingInfo swing)
        {
            if (!Active || !Context.Terrain.TryGetGrid(out VoxelGrid grid)) return;
            Ray ray = swing.Ray;
            StrikeValues strike = swing.Strike;
            float strength = swing.Strength;

            float3 direction = math.normalizesafe((float3)ray.direction);
            if (!grid.TryStrike(ray.origin, direction, strike.Range, out VoxelStrike hit)) return;

            int tier = CaveLayout.TierOf(hit.Cell, grid.Cell);
            if (CaveLayout.Require(tier) > strength) return; // 못 깨는 벽은 평타 쪽에서 알린다

            Context.Terrain.SetChainDirection(direction);
            CollectWaves(grid, hit, direction, strike, tier);
            _next = Time.unscaledTime + _data.WaveGap;
        }

        void CollectWaves(in VoxelGrid grid, in VoxelStrike hit, float3 direction, in StrikeValues strike, int tier)
        {
            // 평타가 깨는 칸은 연쇄 칸 수에 넣지 않고, 그 가장자리에서부터 퍼진다.
            var seen = new HashSet<int3>();
            var wave = new List<int3>();
            var targets = new NativeList<int3>(Allocator.Temp);
            if (strike.Blocks > 0) grid.StrikeBlocks(hit, direction, strike.Blocks, strike.Layers, targets);
            else
            {
                grid.StrikeBounds(hit, direction, strike.Radius, strike.Depth, strike.FrontReach, out int3 min, out int3 max);
                for (int y = min.y; y <= max.y; y++)
                for (int z = min.z; z <= max.z; z++)
                for (int x = min.x; x <= max.x; x++)
                    if (grid.InStrike(new int3(x, y, z), hit, direction, strike.Radius, strike.Depth, strike.FrontReach))
                        targets.Add(new int3(x, y, z));
            }

            for (int i = 0; i < targets.Length; i++)
                if (seen.Add(targets[i]) && grid.IsSolid(targets[i])) wave.Add(targets[i]);

            float reach = _data.Reach;
            int left = Bonus.ChainMax;
            while (wave.Count > 0 && left > 0)
            {
                var following = new List<int3>();
                foreach (int3 from in wave)
                    for (int side = 0; side < 6 && left > 0; side++)
                    {
                        int3 c = from + VoxelFaces.Offset(side);
                        if (!grid.IsSolid(c) || seen.Contains(c)) continue;
                        if (CaveLayout.TierOf(c, grid.Cell) != tier) continue;
                        if (math.distance(grid.CenterOf(c), grid.CenterOf(hit.Cell)) > reach) continue;
                        seen.Add(c);
                        following.Add(c);
                        left--;
                    }

                if (following.Count > 0) _waves.Enqueue(following);
                wave = following;
            }
        }

        /// <summary>남은 시간을 갱신하고, 다음 물결을 VoxelSystem에 넘긴다.</summary>
        public override void Advance()
        {
            Remaining = _duration > 0f ? Mathf.Clamp01((_activeUntil - Time.unscaledTime) / _duration) : 0f;
            if (_wasActive && !Active)
            {
                _wasActive = false;
                Context.Fx.ChainEnd();
            }

            if (_waves.Count == 0 || Time.unscaledTime < _next || !Context.Terrain.HasBridge || Context.Terrain.ChainCells.Length > 0) return;
            DynamicBuffer<ChainCell> cells = Context.Terrain.ChainCells;
            foreach (int3 c in _waves.Dequeue()) cells.Add(new ChainCell { Cell = c });
            Context.Terrain.SetChainLast(_waves.Count == 0);
            _next = Time.unscaledTime + _data.WaveGap;
        }

        public override void ClearEffects()
        {
            _waves.Clear();
            _activeUntil = 0f;
            _wasActive = false;
            _readyAt = 0f;
            if (Context.Terrain.HasBridge) Context.Terrain.ChainCells.Clear(); // 깬 칸 기록은 지형을 새로 만들 때 VoxelSystem이 비운다
        }

        public override string Status()
        {
            float now = Time.unscaledTime;
            if (now < _activeUntil) return string.Format(StringTable.Get(TextKey.MessageChainActive), _activeUntil - now);
            if (now < _readyAt) return string.Format(StringTable.Get(TextKey.MessageChainCooldown), _readyAt - now);
            return string.Format(StringTable.Get(TextKey.MessageChainReady), Bonus.ChainDuration, Bonus.ChainMax);
        }
    }
}
