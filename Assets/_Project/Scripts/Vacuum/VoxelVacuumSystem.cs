using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Rendering;
using Unity.Transforms;
using EcsEntity = Unity.Entities.Entity;

namespace CaveEscape
{
    /// <summary>프레임마다 도는 일반 시뮬레이션 그룹에서 움직여야 눈앞에서 끊겨 보이지 않는다.</summary>
    public partial struct VoxelVacuumSystem : ISystem
    {
        static VacuumRules Rules => GameData.VacuumRules;

        EntityQuery _marked, _sucked, _arrived, _wake, _pulled, _debrisAll;
        float _budget, _blowBudget;
        bool _separated; // 이번 끊김에서 겹침 풀기를 이미 했는가
        uint _seed;
        // 끌려오는 조각 전용 충돌체. 끌려오는 조각끼리와 플레이어 몸에는 부딪히지 않아서, 뭉쳐 날아오다 서로 튕겨 비껴가지 않는다.
        // 지형과 아직 끌려오지 않은 조각과는 그대로 부딪힌다. 충돌 그룹: 2 = 끌려오는 조각, 4 = 플레이어 몸.
        BlobAssetReference<Collider> _pulledCollider;
        public const uint PulledGroup = 2u, PlayerGroup = 4u;

        public void OnCreate(ref SystemState state)
        {
            // BoxDelete는 여기서 "이번에 고른 조각" 표시로 쓴다.
            _marked = SystemAPI.QueryBuilder().WithAll<BoxTag, BoxDelete>().WithNone<BoxSucked, BoxSold, BoxPulled>().Build();
            _pulled = SystemAPI.QueryBuilder().WithAll<BoxPulled>().Build();
            _sucked = SystemAPI.QueryBuilder().WithAll<BoxSucked>().Build();
            _arrived = SystemAPI.QueryBuilder().WithAll<BoxSucked, BoxDelete>().Build();
            _debrisAll = SystemAPI.QueryBuilder().WithAll<BoxTag>().Build();

            _wake = SystemAPI.QueryBuilder().WithAll<BoxFrozen, BoxWake>().Build();

            state.EntityManager.CreateEntity(typeof(VoxelVacuum), typeof(StoredPiece), typeof(RangePiece));
            _seed = 1;
            state.RequireForUpdate<VoxelGrid>();
            state.RequireForUpdate<BoxSettings>();
        }

        public void OnUpdate(ref SystemState state)
        {
            VoxelVacuum vacuum = SystemAPI.GetSingleton<VoxelVacuum>();
            EntityManager em = state.EntityManager;
            EcsEntity tank = SystemAPI.GetSingletonEntity<VoxelVacuum>();
            float dt = SystemAPI.Time.DeltaTime;

            // 들어가는 중인 조각까지 더해서 세야 용량을 넘겨 담지 않는다.
            int stored = em.GetBuffer<StoredPiece>(tank).Length;
            int entering = _sucked.CalculateEntityCount();
            int held = stored + entering;
            vacuum.Stored = stored;
            vacuum.Fill = math.saturate(held / (float)math.max(1, vacuum.Capacity));
            SystemAPI.SetSingleton(vacuum);

            if (vacuum.ShowRange) UpdateRangePieces(ref state, vacuum, tank);
            else
            {
                DynamicBuffer<RangePiece> shown = em.GetBuffer<RangePiece>(tank);
                if (shown.Length > 0) shown.Clear();
            }

            if (!vacuum.Active)
            {
                _budget = 0f;
                if (!_pulled.IsEmptyIgnoreFilter) LetGo(ref state);
                if (!_sucked.IsEmptyIgnoreFilter) Release(ref state, dt);
                if (vacuum.Blow) Blow(ref state, ref vacuum, tank, dt);
                else _blowBudget = 0f;
                return;
            }

            _blowBudget = 0f;
            _separated = false;

            // 가득 찼고 계속 당기지 않는 설정이면 더는 끌지 않는다. 끌려오던 조각은 그 자리에서 떨어진다.
            // 이미 들어가던 조각은 끝까지 들어간다.
            bool pull = held < vacuum.Capacity || vacuum.PullWhenFull;
            if (!pull)
            {
                _budget = 0f;
                if (!_pulled.IsEmptyIgnoreFilter) LetGo(ref state);
            }

            // 초당 개수만큼만 새로 끌어온다. 끌려오는 조각 수 상한은 흡입 속도에 맞춘다.
            VacuumRules rules = Rules;
            if (pull) _budget = math.min(_budget + vacuum.CaptureRate * dt, math.max(1f, vacuum.CaptureRate * rules.CaptureBurst));
            int gathered = _pulled.CalculateEntityCount() + entering;
            int gatherCap = math.max(rules.MinGathered, (int)(vacuum.CaptureRate * rules.GatherFactor));
            int room = math.min((int)_budget, gatherCap - gathered);
            if (pull && room > 0) _budget -= Capture(ref state, vacuum, room);

            // 끌려오는 조각은 물리를 켠 채 입구 쪽으로 속도를 입힌다. 서로 부딪혀 느슨하게 모인다.
            float3 gravity = new float3(0f, -9.81f, 0f);
            if (SystemAPI.TryGetSingleton(out PhysicsStep step)) gravity = step.Gravity;
            float hold = math.max(0.2f, vacuum.HoldRadius);

            if (pull) new BoxPullJob
            {
                Nozzle = vacuum.Nozzle,
                Dt = dt,
                Speed = vacuum.MaxSpeed,
                Hold = hold,
                Follow = math.clamp(vacuum.Acceleration * rules.FollowFactor, rules.FollowRange.x, rules.FollowRange.y),
                BaseSpeed = rules.PullBaseSpeed,
                SpeedPerMeter = rules.PullSpeedPerMeter,
                HoldSpeedRatio = rules.HoldSpeedRatio,
                AngularDamping = rules.PullAngularDamping,
                Gravity = gravity,
            }.ScheduleParallel(state.Dependency).Complete();

            // 자리가 있으면 입구에 가까운 조각부터 크기를 줄이며 들어간다.
            int space = vacuum.Capacity - held;
            if (pull && space > 0) Enter(ref state, vacuum, hold, space);

            new BoxSuckMoveJob
            {
                Nozzle = vacuum.Nozzle,
                ShrinkStart = math.max(0.1f, vacuum.ShrinkStart),
                ShrinkEndScale = vacuum.ShrinkEndScale,
                ArriveDistance = math.max(0.02f, vacuum.ArriveDistance),
                ShrinkCurve = vacuum.ShrinkCurve,
                Dt = dt,
                MaxSpeed = vacuum.MaxSpeed,
                Acceleration = vacuum.Acceleration,
            }.ScheduleParallel(state.Dependency).Complete();

            NativeArray<EcsEntity> arrived = _arrived.ToEntityArray(Allocator.Temp);
            if (arrived.Length == 0) return;

            // 팔 때 다시 쏟아낼 수 있게 색과 크기를 담아 둔다.
            DynamicBuffer<StoredPiece> pieces = em.GetBuffer<StoredPiece>(tank);
            for (int i = 0; i < arrived.Length; i++)
            {
                pieces.Add(new StoredPiece
                {
                    Color = em.GetComponentData<URPMaterialPropertyBaseColor>(arrived[i]).Value,
                    Scale = em.GetComponentData<BoxSucked>(arrived[i]).Scale,
                });
            }

            vacuum.Stored = pieces.Length;
            SystemAPI.SetSingleton(vacuum);
            em.DestroyEntity(arrived);
        }

        /// <summary>흡입 범위(원뿔) 안에 있고 지형에 가려지지 않은 조각을 가까운 순으로 정해진 수까지 버퍼에 담는다.</summary>
        void UpdateRangePieces(ref SystemState state, in VoxelVacuum vacuum, EcsEntity tank)
        {
            EntityManager em = state.EntityManager;
            VoxelGrid grid = SystemAPI.GetSingleton<VoxelGrid>();

            var found = new NativeQueue<RangePiece>(Allocator.TempJob);
            if (grid.Cells.IsCreated)
                new BoxRangeFindJob { Vacuum = vacuum, Grid = grid, SightStep = SightStep, SightMargin = Rules.SightMargin, Found = found.AsParallelWriter() }
                    .ScheduleParallel(state.Dependency).Complete();

            NativeArray<RangePiece> all = found.ToArray(Allocator.Temp);
            found.Dispose();
            int maxShown = Rules.MaxRangeOutlines;
            if (all.Length > maxShown) all.Sort();

            DynamicBuffer<RangePiece> buffer = em.GetBuffer<RangePiece>(tank);
            buffer.Clear();
            for (int i = 0; i < math.min(all.Length, maxShown); i++) buffer.Add(all[i]);
        }

        /// <summary>담긴 조각을 입구에서 와라락 내뿜는다. 마지막에 들어간 조각부터, 같은 색과 크기로 다시 만든다.</summary>
        void Blow(ref SystemState state, ref VoxelVacuum vacuum, EcsEntity tank, float dt)
        {
            EntityManager em = state.EntityManager;
            DynamicBuffer<StoredPiece> stored = em.GetBuffer<StoredPiece>(tank);
            if (stored.Length == 0)
            {
                _blowBudget = 0f;
                return;
            }

            // 입구가 지형 속에 있으면 조각이 겹쳐서 튀므로 내뿜지 않는다.
            VoxelGrid grid = SystemAPI.GetSingleton<VoxelGrid>();
            if (grid.Cells.IsCreated && grid.IsSolid(grid.ToCell(vacuum.Nozzle))) return;

            BoxSettings box = SystemAPI.GetSingleton<BoxSettings>();
            _blowBudget = math.min(_blowBudget + vacuum.BlowRate * dt, math.max(2f, vacuum.BlowRate * Rules.BlowBurst));
            int room = math.max(0, box.MaxCount - _debrisAll.CalculateEntityCount());
            int count = math.min(math.min((int)_blowBudget, stored.Length), room);
            if (count <= 0) return;
            _blowBudget -= count;

            // 구조 변경을 하면 버퍼가 무효가 되므로 먼저 꺼낸다.
            var pieces = new NativeArray<StoredPiece>(count, Allocator.Temp);
            for (int i = 0; i < count; i++) pieces[i] = stored[stored.Length - 1 - i];
            stored.RemoveRange(stored.Length - count, count);
            int left = stored.Length;

            NativeArray<EcsEntity> created = em.Instantiate(box.Prefab, count, Allocator.Temp);

            float3 forward = math.normalizesafe(vacuum.BlowDirection, math.normalizesafe(vacuum.Direction, new float3(0f, 0f, 1f)));
            float3 right = math.normalizesafe(math.cross(forward, new float3(0f, 1f, 0f)), new float3(1f, 0f, 0f));
            float3 up = math.cross(right, forward);

            VacuumRules rules = Rules;
            var random = Random.CreateFromIndex(_seed);
            _seed += (uint)count + 7u;

            for (int i = 0; i < count; i++)
            {
                // 원뿔 안의 무작위 방향. 조각마다 속도를 달리해서 한 덩어리로 날지 않게 한다.
                float angle = random.NextFloat(0f, vacuum.BlowSpread);
                float roll = random.NextFloat(0f, math.PI * 2f);
                float3 direction = forward * math.cos(angle) + (right * math.cos(roll) + up * math.sin(roll)) * math.sin(angle);
                float speed = vacuum.BlowSpeed * random.NextFloat(rules.BlowSpeedRange.x, rules.BlowSpeedRange.y);

                // 같은 프레임에 나온 조각이 겹치지 않게 날아가는 방향으로 흩어 놓는다.
                float3 position = vacuum.Nozzle + forward * random.NextFloat(0f, math.max(0.05f, vacuum.BlowSpeed * dt))
                                  + right * random.NextFloat(-rules.BlowJitter, rules.BlowJitter) + up * random.NextFloat(-rules.BlowJitter, rules.BlowJitter);

                LocalTransform spawned = LocalTransform.FromPositionRotationScale(position, random.NextQuaternionRotation(), pieces[i].Scale);
                em.SetComponentData(created[i], spawned);
                // 프리팹에서 복사된 LocalToWorld(프리팹 위치와 크기)가 이 프레임에 그려지지 않도록 바로 맞춰 둔다
                em.SetComponentData(created[i], new LocalToWorld { Value = spawned.ToMatrix() });
                em.SetComponentData(created[i], new PhysicsVelocity
                {
                    Linear = direction * speed,
                    Angular = random.NextFloat3Direction() * random.NextFloat(rules.BlowSpinRange.x, rules.BlowSpinRange.y),
                });
                em.SetComponentData(created[i], new URPMaterialPropertyBaseColor { Value = pieces[i].Color });
            }

            vacuum.Stored = left;
            vacuum.Fill = math.saturate((left + _sucked.CalculateEntityCount()) / (float)math.max(1, vacuum.Capacity));
            SystemAPI.SetSingleton(vacuum);
        }

        // 간격이 0이면 가림 검사가 끝나지 않으므로 아래로 막는다.
        static float SightStep => math.max(0.05f, Rules.SightStep);

        /// <summary>원뿔 안에 있고 지형에 가려지지 않은 조각을 끌어오기 시작한다. 충돌체는 그대로 둔다.</summary>
        int Capture(ref SystemState state, in VoxelVacuum vacuum, int room)
        {
            VoxelGrid grid = SystemAPI.GetSingleton<VoxelGrid>();
            if (!grid.Cells.IsCreated) return 0;

            new BoxSuckMarkJob { Vacuum = vacuum, Grid = grid, SightStep = SightStep, SightMargin = Rules.SightMargin }.ScheduleParallel(state.Dependency).Complete();

            NativeArray<EcsEntity> entities = _marked.ToEntityArray(Allocator.Temp);
            if (entities.Length == 0) return 0;

            EntityManager em = state.EntityManager;

            // 허용량보다 많이 잡혔으면 가까운 것부터 끌어온다.
            if (entities.Length > room)
            {
                var order = new NativeArray<Candidate>(entities.Length, Allocator.Temp);
                for (int i = 0; i < entities.Length; i++)
                {
                    float3 position = em.GetComponentData<LocalTransform>(entities[i]).Position;
                    order[i] = new Candidate { Distance = math.distancesq(position, vacuum.Eye), Entity = entities[i] };
                }
                order.Sort();

                var nearest = new NativeArray<EcsEntity>(room, Allocator.Temp);
                for (int i = 0; i < room; i++) nearest[i] = order[i].Entity;
                entities = nearest;
            }

            float3 min = float.MaxValue, max = float.MinValue;
            for (int i = 0; i < entities.Length; i++)
            {
                float3 position = em.GetComponentData<LocalTransform>(entities[i]).Position;
                min = math.min(min, position);
                max = math.max(max, position);
            }

            // 굳어 있던 조각은 다시 동적으로 만든다. 이미 움직이던 조각은 그대로 둔다.
            em.RemoveComponent<BoxFrozen>(entities);
            em.AddComponent<PhysicsVelocity>(entities);
            em.AddComponent<BoxPulled>(entities);
            EnsurePulledCollider(em, SystemAPI.GetSingleton<BoxSettings>().Prefab);
            for (int i = 0; i < entities.Length; i++) em.SetComponentData(entities[i], new PhysicsCollider { Value = _pulledCollider });
            for (int i = 0; i < entities.Length; i++) em.SetComponentEnabled<BoxDelete>(entities[i], false); // 표시를 지운다

            // 끌려간 조각 위에 굳어 있던 조각도 다시 떨어뜨린다.
            float3 center = (min + max) * 0.5f;
            center.y = min.y;
            new BoxMarkWakeJob { Center = center, Radius = math.length(max.xz - min.xz) * 0.5f + Rules.CaptureWakeMargin }
                .ScheduleParallel(state.Dependency).Complete();

            NativeArray<EcsEntity> woken = _wake.ToEntityArray(Allocator.Temp);
            if (woken.Length > 0)
            {
                em.RemoveComponent<BoxFrozen>(woken);
                em.AddComponent<PhysicsVelocity>(woken);
            }

            return entities.Length;
        }

        /// <summary>입구 반경 안에 들어온 조각을 가까운 순서로 들어가는 상태로 바꾼다. 이때부터 충돌체를 뗀다.</summary>
        void Enter(ref SystemState state, in VoxelVacuum vacuum, float hold, int space)
        {
            NativeArray<EcsEntity> pulled = _pulled.ToEntityArray(Allocator.Temp);
            if (pulled.Length == 0) return;

            EntityManager em = state.EntityManager;
            var near = new NativeList<Candidate>(pulled.Length, Allocator.Temp);
            for (int i = 0; i < pulled.Length; i++)
            {
                float distance = math.distance(em.GetComponentData<LocalTransform>(pulled[i]).Position, vacuum.Nozzle);
                if (distance <= hold) near.Add(new Candidate { Distance = distance, Entity = pulled[i] });
            }

            if (near.Length == 0) return;
            near.AsArray().Sort();

            int count = math.min(near.Length, space);
            var chosen = new NativeArray<EcsEntity>(count, Allocator.Temp);
            var scales = new NativeArray<float>(count, Allocator.Temp);
            var starts = new NativeArray<float>(count, Allocator.Temp);
            for (int i = 0; i < count; i++)
            {
                chosen[i] = near[i].Entity;
                scales[i] = em.GetComponentData<LocalTransform>(chosen[i]).Scale;
                starts[i] = near[i].Distance;
            }

            em.RemoveComponent<BoxPulled>(chosen);
            em.RemoveComponent<PhysicsVelocity>(chosen);
            em.RemoveComponent<PhysicsCollider>(chosen);
            em.AddComponent<BoxSucked>(chosen);
            for (int i = 0; i < count; i++)
                em.SetComponentData(chosen[i], new BoxSucked { Scale = scales[i], StartDistance = starts[i], Speed = Rules.EnterSpeed });
        }

        /// <summary>박스 프리팹의 충돌체를 복사해 충돌 그룹만 바꾼 것을 한 번 만든다.</summary>
        void EnsurePulledCollider(EntityManager em, EcsEntity prefab)
        {
            if (_pulledCollider.IsCreated) return;

            PhysicsCollider original = em.GetComponentData<PhysicsCollider>(prefab);
            _pulledCollider = original.Value.Value.Clone();
            _pulledCollider.Value.SetCollisionFilter(new CollisionFilter
            {
                BelongsTo = PulledGroup,
                CollidesWith = ~(PulledGroup | PlayerGroup),
                GroupIndex = 0,
            });
        }

        public void OnDestroy(ref SystemState state)
        {
            if (_pulledCollider.IsCreated) _pulledCollider.Dispose();
        }

        /// <summary>버튼을 떼면 끌려오던 조각은 충돌체를 그대로 둔 채 속도만 줄여서 그 자리에서 떨어진다.</summary>
        void LetGo(ref SystemState state)
        {
            EntityManager em = state.EntityManager;
            NativeArray<EcsEntity> pulled = _pulled.ToEntityArray(Allocator.Temp);
            PhysicsCollider normal = em.GetComponentData<PhysicsCollider>(SystemAPI.GetSingleton<BoxSettings>().Prefab);
            for (int i = 0; i < pulled.Length; i++)
            {
                em.SetComponentData(pulled[i], normal); // 다시 보통 충돌체로
                if (!em.HasComponent<PhysicsVelocity>(pulled[i])) continue;
                PhysicsVelocity velocity = em.GetComponentData<PhysicsVelocity>(pulled[i]);
                velocity.Linear *= Rules.LetGoSpeedKeep;
                em.SetComponentData(pulled[i], velocity);
            }

            em.RemoveComponent<BoxPulled>(pulled);
        }

        /// <summary>겹쳐 있는 조각들을 서로 밀어내 간격을 만든다. 충돌체를 켜기 전에 해야 폭발하지 않는다.</summary>
        void Separate(ref SystemState state, NativeArray<EcsEntity> entities)
        {
            EntityManager em = state.EntityManager;
            int count = entities.Length;
            var positions = new NativeArray<float3>(count, Allocator.TempJob);
            var sizes = new NativeArray<float>(count, Allocator.TempJob);

            for (int i = 0; i < count; i++)
            {
                positions[i] = em.GetComponentData<LocalTransform>(entities[i]).Position;
                sizes[i] = em.GetComponentData<BoxSucked>(entities[i]).Scale;
            }

            new BoxSeparateJob
            {
                Positions = positions, Sizes = sizes, Grid = SystemAPI.GetSingleton<VoxelGrid>(),
                Iterations = Rules.SeparateIterations, Gap = Rules.SeparateGap, PushRatio = Rules.SeparatePush,
            }.Run();

            for (int i = 0; i < count; i++)
            {
                LocalTransform transform = em.GetComponentData<LocalTransform>(entities[i]);
                transform.Position = positions[i];
                em.SetComponentData(entities[i], transform);
            }

            positions.Dispose();
            sizes.Dispose();
        }

        /// <summary>흡입 후보. 가까운 것부터 고르도록 거리로 정렬한다.</summary>
        struct Candidate : System.IComparable<Candidate>
        {
            public float Distance;
            public EcsEntity Entity;
            public int CompareTo(Candidate other) => Distance.CompareTo(other.Distance);
        }

        /// <summary>
        /// 버튼을 떼면 날아오던 조각이 그 자리에서 떨어진다. 먼저 겹친 조각을 전부 밀어서 떼어 놓고,
        /// 충돌체는 프레임마다 나눠서 켠다. 전부 정해진 시간 안에 풀린다.
        /// </summary>
        void Release(ref SystemState state, float dt)
        {
            EntityManager em = state.EntityManager;
            PhysicsCollider collider = em.GetComponentData<PhysicsCollider>(SystemAPI.GetSingleton<BoxSettings>().Prefab);
            NativeArray<EcsEntity> all = _sucked.ToEntityArray(Allocator.Temp);

            int count = math.min(all.Length, math.max(Rules.ReleasePerFrame, (int)math.ceil(all.Length * dt / Rules.ReleaseTime)));
            NativeArray<EcsEntity> entities = all.GetSubArray(0, count);

            if (!_separated)
            {
                Separate(ref state, all);
                _separated = true;
            }

            for (int i = 0; i < count; i++)
            {
                LocalTransform transform = em.GetComponentData<LocalTransform>(entities[i]);
                transform.Scale = em.GetComponentData<BoxSucked>(entities[i]).Scale;
                em.SetComponentData(entities[i], transform);
            }

            em.RemoveComponent<BoxSucked>(entities);
            em.AddComponent<PhysicsCollider>(entities);
            em.AddComponent<PhysicsVelocity>(entities);
            for (int i = 0; i < count; i++) em.SetComponentData(entities[i], collider);
        }
    }
}
