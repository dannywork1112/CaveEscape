using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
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
    // BoxSettings가 있는 씬에서만 돈다. 게임의 서브씬(CaveSub, VoxelDigSub)도 이 설정을 굽는다.

    /// <summary>명령 처리: 삭제, 깨우기, 생성. 구조 변경은 batch API로 한 번에 한다.</summary>
    [UpdateInGroup(typeof(BeforePhysicsSystemGroup))]
    public partial struct BoxCommandSystem : ISystem
    {
        const float SpawnInterval = 0.15f;

        EntityQuery _boxes, _frozen, _delete, _wake;
        double _nextSpawn;
        uint _seed;

        public void OnCreate(ref SystemState state)
        {
            _boxes = SystemAPI.QueryBuilder().WithAll<BoxTag>().Build();
            _frozen = SystemAPI.QueryBuilder().WithAll<BoxFrozen>().Build();
            _delete = SystemAPI.QueryBuilder().WithAll<BoxTag, BoxDelete>().Build();
            _wake = SystemAPI.QueryBuilder().WithAll<BoxFrozen, BoxWake>().Build();
            state.RequireForUpdate<BoxSettings>();
            state.RequireForUpdate<PhysicsWorldSingleton>();
            _seed = 1;
        }

        public void OnUpdate(ref SystemState state)
        {
            BoxSettings settings = SystemAPI.GetSingleton<BoxSettings>();
            BoxCommand command = SystemAPI.GetSingleton<BoxCommand>();

            // 구조 변경 전에 명령을 복사해 두고 비운다.
            BoxCommand next = command;
            next.DeleteCount = 0;
            next.DeleteAll = next.Brush = next.WakeAll = false;
            if (command.DeleteAll) next.SpawnPending = 0;
            SystemAPI.SetSingleton(next);

            EntityManager em = state.EntityManager;

            if (command.DeleteAll)
            {
                em.DestroyEntity(_boxes);
                return;
            }

            if (command.Brush) Brush(ref state, command);

            if (command.DeleteCount > 0)
            {
                NativeArray<EcsEntity> all = _boxes.ToEntityArray(Allocator.Temp);
                int n = math.min(command.DeleteCount, all.Length);
                if (n > 0) em.DestroyEntity(all.GetSubArray(all.Length - n, n));
                command.WakeAll = true; // 받침이 사라졌을 수 있다
            }

            if (command.WakeAll) Wake(em, _frozen.ToEntityArray(Allocator.Temp));

            double now = SystemAPI.Time.ElapsedTime;
            if (command.SpawnPending > 0 && now >= _nextSpawn)
            {
                _nextSpawn = now + SpawnInterval;
                Spawn(ref state, settings, command);
            }
        }

        void Brush(ref SystemState state, in BoxCommand command)
        {
            EntityManager em = state.EntityManager;
            em.CompleteDependencyBeforeRO<PhysicsWorldSingleton>();
            var world = SystemAPI.GetSingleton<PhysicsWorldSingleton>();

            var ray = new RaycastInput
            {
                Start = command.RayStart,
                End = command.RayEnd,
                Filter = CollisionFilter.Default,
            };
            if (!world.CastRay(ray, out RaycastHit hit)) return;

            new BoxMarkDeleteJob { Center = hit.Position, RadiusSq = command.BrushRadius * command.BrushRadius }
                .ScheduleParallel(state.Dependency).Complete();

            NativeArray<EcsEntity> doomed = _delete.ToEntityArray(Allocator.Temp);
            if (doomed.Length == 0) return;
            em.DestroyEntity(doomed);

            // 지운 자리 위에 얹혀 굳어 있던 박스를 깨운다.
            new BoxMarkWakeJob { Center = hit.Position, Radius = command.BrushRadius + 2f }
                .ScheduleParallel(state.Dependency).Complete();
            Wake(em, _wake.ToEntityArray(Allocator.Temp));
        }

        static void Wake(EntityManager em, NativeArray<EcsEntity> entities)
        {
            if (entities.Length == 0) return;
            em.RemoveComponent<BoxFrozen>(entities);
            em.AddComponent<PhysicsVelocity>(entities);
        }

        void Spawn(ref SystemState state, in BoxSettings settings, in BoxCommand command)
        {
            EntityManager em = state.EntityManager;

            int room = settings.MaxCount - _boxes.CalculateEntityCount();
            int maxSide = (int)math.floor(settings.RoomHalf * 2f / settings.Spacing);
            int count = math.min(math.min(command.SpawnPending, room), maxSide * maxSide);

            BoxCommand remaining = SystemAPI.GetSingleton<BoxCommand>();
            remaining.SpawnPending = room <= count ? 0 : command.SpawnPending - count;
            SystemAPI.SetSingleton(remaining);
            if (count <= 0) return;

            // 한 번에 정사각형 한 층. 겹쳐서 생성하면 접촉이 폭증하므로 격자로 놓는다.
            int side = (int)math.ceil(math.sqrt(count));
            float half = side * settings.Spacing * 0.5f;
            float limit = math.max(0f, settings.RoomHalf - half);
            float2 center = math.clamp(command.SpawnCenter.xz, -limit, limit);

            // 생성 영역에 이미 쌓인 높이 위에서 떨어뜨린다.
            var top = new NativeReference<float>(Allocator.TempJob);
            new BoxTopJob { Min = center - half - 1f, Max = center + half + 1f, Top = top }.Run();
            float height = math.max(8f, top.Value + settings.Spacing * 1.5f);
            top.Dispose();

            float scale = em.GetComponentData<LocalTransform>(settings.Prefab).Scale;
            NativeArray<EcsEntity> created = em.Instantiate(settings.Prefab, count, Allocator.TempJob);

            JobHandle handle = new BoxInitJob
            {
                Created = created,
                Transforms = SystemAPI.GetComponentLookup<LocalTransform>(),
                Velocities = SystemAPI.GetComponentLookup<PhysicsVelocity>(),
                Colors = SystemAPI.GetComponentLookup<URPMaterialPropertyBaseColor>(),
                Side = side,
                Spacing = settings.Spacing,
                Origin = new float3(center.x - half, height, center.y - half),
                Scale = scale,
                Seed = _seed,
            }.Schedule(count, 128, state.Dependency);

            _seed += (uint)count;
            state.Dependency = created.Dispose(handle);
        }
    }
}
