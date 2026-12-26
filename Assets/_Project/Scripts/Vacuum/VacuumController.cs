using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>청소기 입력과 업그레이드를 <see cref="VoxelVacuum"/> 값으로 옮긴다. 흡입 처리는 VoxelVacuumSystem이 한다.</summary>
    public sealed class VacuumController : IUpgradable, ISaveable
    {
        const int CurveSamples = 24; // FixedList128Bytes에 담을 커브 표본 수

        readonly DigEcs _ecs;
        readonly VacuumProfile _profile;
        readonly VacuumViewSettings _view;
        readonly UpgradeStat[] _stats;     // 청소기 강화 표의 능력치
        readonly UpgradeLevels _levels;
        readonly GameFx _fx;
        VacuumValues _values;

        public VacuumController(DigEcs ecs, VacuumProfile profile, VacuumViewSettings view, VacuumUpgradeTable table, GameFx fx)
        {
            _ecs = ecs;
            _profile = profile;
            _view = view;
            _stats = System.Array.FindAll(table.Stats, stat => stat != null);
            _levels = new UpgradeLevels(_stats.Length);
            _fx = fx;
            _values = profile.ToValues();
        }

        public int Stored { get; private set; }
        public float Fill { get; private set; }
        /// <summary>이번 프레임의 흡입 조작. <see cref="SuctionAction"/>이 켠다.</summary>
        public bool Suck { get; set; }
        /// <summary>이번 프레임의 내뿜기 조작. <see cref="BlowAction"/>이 켠다.</summary>
        public bool Blow { get; set; }

        /// <summary>조작은 프레임마다 새로 받는다.</summary>
        public void BeginFrame() => Suck = Blow = false;
        /// <summary>입구가 향하는 조준선 위의 점까지 거리 (m).</summary>
        public float AimDistance { get; private set; } = GameData.Tool.AimStartDistance;
        /// <summary>흡입 원뿔의 반각 (라디안).</summary>
        public float HalfAngle => _values.Angle * Mathf.Deg2Rad;
        public float Range => _values.Range * Boost(UpgradeTarget.VacuumRange);
        public int Capacity => Mathf.RoundToInt(_values.Capacity * Boost(UpgradeTarget.TankCapacity));

        // 강화

        public int Count => _stats.Length;
        public UpgradeStat Stat(int item) => _stats[item];
        public int Level(int item) => _levels[item];

        // 단서 수를 정하지 않았으면(동굴이 아니거나 모두 해금) 상한 없음
        public int Cap(int item, int clues) => clues != int.MaxValue && _stats[item] is VacuumStat stat ? stat.CapAt(clues) : _stats[item].MaxLevel;

        public void Raise(int item) => _levels.Raise(item);
        public void ResetLevels() => _levels.Clear();

        /// <summary>담아 둔 조각을 비운다. 새 판을 시작할 때 쓴다.</summary>
        public void ClearCargo()
        {
            if (_ecs.Vacuum.IsEmptyIgnoreFilter) return;
            _ecs.World.EntityManager.GetBuffer<StoredPiece>(_ecs.Vacuum.GetSingletonEntity()).Clear();
            Stored = 0;
        }

        public void MaxLevels()
        {
            for (int i = 0; i < _stats.Length; i++) _levels.Set(i, _stats[i].MaxLevel);
        }

        // 저장: 강화 단계와 담아 둔 조각

        public void Capture(SaveData data)
        {
            for (int i = 0; i < _stats.Length; i++)
                data.Upgrades.Add(new SavedUpgrade { Owner = string.Empty, Item = _stats[i].NameKey, Level = _levels[i] });
            data.Cargo = _ecs.Vacuum.IsEmptyIgnoreFilter
                ? System.Array.Empty<StoredPiece>()
                : _ecs.World.EntityManager.GetBuffer<StoredPiece>(_ecs.Vacuum.GetSingletonEntity()).AsNativeArray().ToArray();
        }

        public void Restore(SaveData data)
        {
            foreach (SavedUpgrade saved in data.Upgrades)
            {
                if (!string.IsNullOrEmpty(saved.Owner)) continue;
                for (int i = 0; i < _stats.Length; i++)
                    if (_stats[i].NameKey == saved.Item) _levels.Set(i, Mathf.Min(saved.Level, _stats[i].MaxLevel));
            }

            if (_ecs.Vacuum.IsEmptyIgnoreFilter || data.Cargo == null) return;
            var pieces = _ecs.World.EntityManager.GetBuffer<StoredPiece>(_ecs.Vacuum.GetSingletonEntity());
            pieces.Clear();
            foreach (StoredPiece piece in data.Cargo) pieces.Add(piece);
            Stored = pieces.Length;
        }

        /// <summary>모든 능력치가 이 옵션에 주는 배율을 곱한 값.</summary>
        float Boost(UpgradeTarget target)
        {
            float boost = 1f;
            for (int i = 0; i < _stats.Length; i++)
            {
                UpgradeStat stat = _stats[i];
                if (stat.Effects == null) continue;
                foreach (UpgradeEffect effect in stat.Effects)
                    if (effect != null && effect.Target == target) boost *= stat.Multiplier(effect, _levels[i]);
            }
            return boost;
        }

        /// <summary>에셋 값을 다시 읽는다. 플레이 중에 에셋을 고치면 바로 반영된다.</summary>
        public void Refresh() => _values = _profile.ToValues();

        public void Update(Ray ray, Transform view, bool showRange)
        {
            if (_ecs.Vacuum.IsEmptyIgnoreFilter) return;

            VoxelVacuum vacuum = _ecs.Vacuum.GetSingleton<VoxelVacuum>();
            vacuum.Active = Suck;
            vacuum.ShowRange = showRange;
            vacuum.Blow = Blow && !Suck;
            // 탱크가 커진 만큼 내뿜는 속도도 비례해서 늘려, 가득 찬 탱크를 비우는 시간이 탱크 크기와 상관없이 같게 한다.
            vacuum.BlowRate = _values.BlowRate * (Capacity / (float)Mathf.Max(1, _values.Capacity)) * Boost(UpgradeTarget.BlowRate);
            vacuum.BlowSpeed = _values.BlowSpeed;
            vacuum.BlowSpread = _values.BlowSpread * Mathf.Deg2Rad;
            vacuum.Eye = ray.origin;
            vacuum.Direction = ray.direction;
            UpdateAimDistance(ray);
            // 내뿜는 방향은 입구에서 조준선이 닿는 점으로 곧게 향한다. 모델용 머리 기울기는 넣지 않는다.
            Vector3 nozzle = view.TransformPoint(_view.NozzleLocal);
            Vector3 blowTarget = ray.origin + ray.direction * BlowAimDistance(ray);
            vacuum.BlowDirection = (blowTarget - nozzle).normalized;
            vacuum.Nozzle = nozzle;
            vacuum.Range = Range;
            vacuum.CosAngle = Mathf.Cos(HalfAngle);
            vacuum.MaxSpeed = _values.Speed * Boost(UpgradeTarget.VacuumSpeed);
            vacuum.Acceleration = _values.Acceleration;
            vacuum.Capacity = Capacity;
            vacuum.CaptureRate = _values.CaptureRate * Boost(UpgradeTarget.VacuumCapture);
            vacuum.ShrinkStart = _values.ShrinkStart;
            vacuum.ShrinkEndScale = _values.ShrinkEndScale;
            vacuum.ArriveDistance = _values.ArriveDistance;
            vacuum.ShrinkCurve = Sample(_values.ShrinkEase);
            vacuum.HoldRadius = _values.HoldRadius;
            vacuum.PullWhenFull = _values.PullWhenFull;
            Stored = vacuum.Stored;
            Fill = vacuum.Fill;
            _ecs.Vacuum.SetSingleton(vacuum);
            _fx.UpdateVacuum(vacuum.Active, vacuum.Blow && Stored > 0, Fill, Stored, vacuum.Capacity,
                nozzle, ray.direction, vacuum.Range, _values.Angle);
        }

        // Job에서 쓸 수 있게 커브를 일정한 수의 값으로 옮긴다.
        static FixedList128Bytes<float> Sample(AnimationCurve curve)
        {
            curve ??= AnimationCurve.Linear(0f, 0f, 1f, 1f);
            var samples = new FixedList128Bytes<float>();
            for (int i = 0; i < CurveSamples; i++) samples.Add(Mathf.Clamp01(curve.Evaluate(i / (CurveSamples - 1f))));
            return samples;
        }

        void UpdateAimDistance(Ray ray)
        {
            float target = _view.AimDistanceFixed;
            if (_view.AimAtTerrain && TryTerrainDistance(ray, GameData.Tool.AimMaxDistance, out float hit))
                target = Mathf.Clamp(hit, GameData.Tool.AimMinDistance, GameData.Tool.AimMaxDistance);
            AimDistance = Mathf.Lerp(AimDistance, target, 1f - Mathf.Exp(-GameData.Tool.AimFollowSpeed * Time.unscaledDeltaTime));
        }

        /// <summary>조준선이 닿는 지형까지의 거리. 닿는 곳이 없으면 멀리 있는 점으로 본다.</summary>
        float BlowAimDistance(Ray ray) => TryTerrainDistance(ray, GameData.Tool.BlowMaxDistance, out float hit)
            ? Mathf.Clamp(hit, GameData.Tool.BlowMinDistance, GameData.Tool.BlowMaxDistance)
            : GameData.Tool.BlowDefaultDistance;

        bool TryTerrainDistance(Ray ray, float range, out float distance)
        {
            distance = 0f;
            if (!_ecs.TryGetGrid(out VoxelGrid grid) ||
                !grid.TryStrike(ray.origin, math.normalizesafe((float3)ray.direction), range, out VoxelStrike hit)) return false;
            distance = hit.FromEye;
            return true;
        }
    }
}
