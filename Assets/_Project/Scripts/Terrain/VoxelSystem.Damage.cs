using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Physics.Systems;
using Unity.Rendering;
using Unity.Transforms;
using EcsEntity = Unity.Entities.Entity;

namespace CaveEscape
{
    // VoxelSystem의 피해: 평타·검기·연쇄 채굴이 칸을 깨는 규칙.
    public partial struct VoxelSystem
    {
        // 때리기

        void Hit(ref SystemState state, in VoxelSettings settings, in BoxSettings box, in VoxelCommand command)
        {
            var grid = new VoxelGrid { Cells = _grid, Dim = _dim, Cell = _cell };
            float3 direction = math.normalizesafe(command.RayDirection);
            if (!grid.TryStrike(command.RayOrigin, direction, command.Range, out VoxelStrike strike)) return;

            float3 point = strike.Point;
            float3 surface = strike.Normal;

            var removed = new NativeList<int>(Allocator.Temp);
            int damaged = 0; // 깨지지는 않았지만 피해를 입은 칸 수
            var targets = new NativeList<int3>(Allocator.Temp);
            if (command.Blocks > 0) grid.StrikeBlocks(strike, direction, command.Blocks, command.Layers, targets);
            else
            {
                grid.StrikeBounds(strike, direction, command.Radius, command.Depth, command.Front, out int3 min, out int3 max);
                for (int y = min.y; y <= max.y; y++)
                for (int z = min.z; z <= max.z; z++)
                for (int x = min.x; x <= max.x; x++)
                    if (grid.InStrike(new int3(x, y, z), strike, direction, command.Radius, command.Depth, command.Front)) targets.Add(new int3(x, y, z));
            }

            for (int t = 0; t < targets.Length; t++)
            {
                if (Damage(ref state, targets[t], command.Power, command.Strength, out bool hurt)) removed.Add(Index(targets[t]));
                if (hurt) damaged++;
            }

            Report(ref state, point, surface, removed.Length, strike.Cell, false, removed.Length == 0 && damaged == 0);

            if (removed.Length == 0)
            {
                if (damaged == 0)
                {
                    VoxelFeedback feedback = state.EntityManager.GetComponentData<VoxelFeedback>(_bridge);
                    feedback.Need = CaveLayout.Require(CaveLayout.TierOf(strike.Cell, _cell));
                    feedback.Tick++;
                    state.EntityManager.SetComponentData(_bridge, feedback);
                }
                return;
            }

            Scatter(ref state, settings, box, command, removed, command.Split, point, command.RayDirection, surface,
                    math.max(command.Radius, command.Depth) + Rules.WakeMargin);

            if (command.Collapse)
            {
                // 파낸 자리와 닿아 있던 블록만 받침을 확인한다. 격자 전체를 훑지 않는다.
                CheckSupport(new NativeArray<int>(removed.AsArray(), Allocator.TempJob));
            }
        }

        /// <summary>칸 하나에 피해를 준다. 깨졌으면 true. 깨지지 않고 피해만 쌓였으면 damaged가 true.</summary>
        bool Damage(ref SystemState state, int3 c, float power, float strength, out bool damaged)
        {
            damaged = false;
            int tier = CaveLayout.TierOf(c, _cell);
            if (CaveLayout.Require(tier) > strength) return false;

            // 단단한 벽일수록 한 번에 입는 피해가 적다. 피해는 쌓이고, 1이 되면 깨진다.
            int index = Index(c);
            float dealt = (power > 0f ? power : 1f) * Resist(tier);
            _damage.TryGetValue(index, out float total);
            total += dealt;
            if (total >= 0.999f)
            {
                _damage.Remove(index);
                return true;
            }

            _damage[index] = total;
            damaged = true;
            if (_entities[index] != EcsEntity.Null)
            {
                float4 baseColor = ColorOf(c);
                float dim = 1f - Rules.CrackDarken * total; // 금이 갈수록 어두워진다
                state.EntityManager.SetComponentData(_entities[index],
                    new URPMaterialPropertyBaseColor { Value = new float4(baseColor.xyz * dim, 1f) });
            }
            return false;
        }

        // 검기

        /// <summary>검기가 지나간 칸에 피해를 주고, 깨진 칸은 검기가 가는 쪽으로 튀게 한다.</summary>
        void Wave(ref SystemState state, in VoxelSettings settings, in BoxSettings box, in VoxelCommand command)
        {
            var removed = new NativeList<int>(Allocator.Temp);
            var vanished = new NativeList<int>(Allocator.Temp); // 조각 없이 사라지는 칸
            DynamicBuffer<WaveHit> hits = state.EntityManager.GetBuffer<WaveHit>(_bridge);
            var broken = new NativeHashSet<int>(hits.Length, Allocator.Temp);
            for (int i = 0; i < hits.Length; i++)
            {
                WaveHit hit = hits[i];
                int3 c = hit.Cell;
                if (!TrySolid(c, out int index) || broken.Contains(index)) continue;
                if (!Damage(ref state, c, hit.Power, hit.Strength, out _)) continue;
                broken.Add(index);
                if (hit.NoDebris) vanished.Add(index);
                else removed.Add(index);
            }

            hits.Clear(); // 아래의 구조 변경 전에 비운다
            if (removed.Length + vanished.Length == 0) return;

            int3 first = Coord(removed.Length > 0 ? removed[0] : vanished[0]);
            float3 point = Origin() + ((float3)first + 0.5f) * _cell;
            float3 direction = math.normalizesafe(state.EntityManager.GetComponentData<VoxelWave>(_bridge).Direction, new float3(0f, 0f, 1f));
            Report(ref state, point, -direction, removed.Length + vanished.Length, first, true, false);

            Scatter(ref state, settings, box, command, removed, math.max(1, command.Split), point, direction, -direction,
                    Rules.ChainWakeRadius);
            Erase(state.EntityManager, settings, box, vanished);

            if (command.Collapse)
            {
                foreach (int index in vanished) removed.Add(index); // 받침 검사는 사라진 칸까지 본다
                CheckSupport(new NativeArray<int>(removed.AsArray(), Allocator.TempJob));
            }
        }

        // 연쇄 채굴

        /// <summary>컨트롤러가 고른 칸들을 한 번에 깬다. 강도 확인은 고를 때 끝났다. 쌓인 피해와 상관없이 깨진다.</summary>
        void Chain(ref SystemState state, in VoxelSettings settings, in BoxSettings box, in VoxelCommand command)
        {
            var removed = new NativeList<int>(Allocator.Temp);
            DynamicBuffer<ChainCell> cells = state.EntityManager.GetBuffer<ChainCell>(_bridge);
            VoxelChain chain = state.EntityManager.GetComponentData<VoxelChain>(_bridge);
            for (int i = 0; i < cells.Length; i++)
            {
                if (!TrySolid(cells[i].Cell, out int index)) continue;
                if (_damage.IsCreated) _damage.Remove(index);
                removed.Add(index);
            }

            cells.Clear(); // 아래의 구조 변경 전에 비운다
            _chainRemoved.AddRange(removed.AsArray());
            if (removed.Length == 0) { SupportAfterChain(command, chain.Last); return; }

            int3 first = Coord(removed[0]);
            float3 point = Origin() + ((float3)first + 0.5f) * _cell;
            float3 direction = math.normalizesafe(chain.Direction, new float3(0f, 0f, 1f));
            Report(ref state, point, -direction, removed.Length, first, false, false);

            Scatter(ref state, settings, box, command, removed, math.max(1, command.Split), point, direction, -direction,
                    Rules.ChainWakeRadius);
            SupportAfterChain(command, chain.Last);
        }

        /// <summary>물결마다 확인하면 캐는 도중에 무너지므로, 마지막 물결이 끝난 뒤 한 번만 받침을 확인한다.</summary>
        void SupportAfterChain(in VoxelCommand command, bool last)
        {
            if (!last) return;
            if (command.Collapse && _chainRemoved.Length > 0)
            {
                CheckSupport(new NativeArray<int>(_chainRemoved.AsArray(), Allocator.TempJob));
            }

            _chainRemoved.Clear();
        }

        /// <summary>이번 타격의 결과를 소리·화면 효과가 읽을 수 있게 남긴다.</summary>
        void Report(ref SystemState state, float3 point, float3 normal, int count, int3 cell, bool soft, bool blocked)
        {
            VoxelFeedback feedback = state.EntityManager.GetComponentData<VoxelFeedback>(_bridge);
            feedback.HitPoint = point;
            feedback.HitNormal = normal;
            feedback.HitCount = count;
            feedback.HitTier = CaveLayout.TierOf(cell, _cell);
            feedback.HitColor = ColorOf(cell);
            feedback.HitBlocked = blocked;
            feedback.HitSoft = soft;
            feedback.HitTick++;
            state.EntityManager.SetComponentData(_bridge, feedback);
        }
    }
}
