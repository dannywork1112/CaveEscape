using Unity.Burst;
using Unity.Burst.Intrinsics;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using EcsEntity = Unity.Entities.Entity;

namespace CaveEscape
{
    /// <summary>분쇄기에 들어간 조각을 팔아 수익에 더하고 날아가는 연출을 처리한다.</summary>
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateAfter(typeof(VoxelVacuumSystem))]
    public partial struct VoxelSellSystem : ISystem
    {
        EntityQuery _sold, _expired, _crushable;
        float _active;
        uint _seed;

        public void OnCreate(ref SystemState state)
        {
            _sold = SystemAPI.QueryBuilder().WithAll<BoxSold>().Build();
            _expired = SystemAPI.QueryBuilder().WithAll<BoxSold, BoxDelete>().Build();
            _crushable = SystemAPI.QueryBuilder().WithAll<BoxTag, LocalTransform>().WithNone<BoxSucked, BoxSold, BoxPulled>().Build();
            _seed = 1;

            EcsEntity sellEntity = state.EntityManager.CreateEntity(typeof(VoxelSell));
            state.EntityManager.AddBuffer<SellPad>(sellEntity);
            state.RequireForUpdate<VoxelGrid>();
            state.RequireForUpdate<BoxSettings>();
        }

        public void OnUpdate(ref SystemState state)
        {
            float dt = SystemAPI.Time.DeltaTime;
            Crush(ref state, math.min(dt, 0.05f));

            if (_sold.IsEmptyIgnoreFilter) return;
            SellRules rules = GameData.SellRules;
            new BoxSoldJob { Dt = dt, ArcHeight = rules.ArcHeight, SpinSpeed = rules.SpinSpeed, ShrinkSpeed = rules.ShrinkSpeed }.ScheduleParallel(state.Dependency).Complete();

            NativeArray<EcsEntity> expired = _expired.ToEntityArray(Allocator.Temp);
            if (expired.Length > 0) state.EntityManager.DestroyEntity(expired);
        }

        static float3 NearestCenter(float3 position, NativeArray<float3> centers)
        {
            float3 best = centers[0];
            float bestDistance = math.lengthsq(position - best);
            for (int i = 1; i < centers.Length; i++)
            {
                float d = math.lengthsq(position - centers[i]);
                if (d < bestDistance) { bestDistance = d; best = centers[i]; }
            }

            return best;
        }

        /// <summary>분쇄기 입구에 들어온 조각을 돈으로 바꾸고, 물리를 떼서 입구 아래로 갈려 들어가게 한다.</summary>
        void Crush(ref SystemState state, float dt)
        {
            EntityManager em = state.EntityManager;
            EcsEntity sellEntity = SystemAPI.GetSingletonEntity<VoxelSell>();
            VoxelSell sell = SystemAPI.GetSingleton<VoxelSell>();
            float3 mainCenter = VoxelSell.Center;

            // 분쇄기 입구 목록: 시작 지점 + 파이프로 이은 곳들
            DynamicBuffer<SellPad> pads = em.GetBuffer<SellPad>(sellEntity);
            var centers = new NativeArray<float3>(1 + pads.Length, Allocator.TempJob);
            centers[0] = mainCenter;
            for (int i = 0; i < pads.Length; i++) centers[1 + i] = pads[i].Center;

            _active = math.max(0f, _active - dt);

            var found = new NativeQueue<EcsEntity>(Allocator.TempJob);
            new BoxCrushFindJob
            {
                Centers = centers,
                HalfX = VoxelSell.HalfX,
                HalfZ = VoxelSell.HalfZ,
                Top = VoxelSell.Top,
                EntityType = state.GetEntityTypeHandle(),
                TransformType = state.GetComponentTypeHandle<LocalTransform>(true),
                Found = found.AsParallelWriter(),
            }.ScheduleParallel(_crushable, state.Dependency).Complete();
            NativeArray<EcsEntity> entities = found.ToArray(Allocator.Temp);
            found.Dispose();

            int count = entities.Length;
            if (count > 0)
            {
                SellRules rules = GameData.SellRules;
                _active = rules.PouringHold;

                var starts = new NativeArray<float3>(count, Allocator.Temp);
                var scales = new NativeArray<float>(count, Allocator.Temp);
                for (int i = 0; i < count; i++)
                {
                    LocalTransform transform = em.GetComponentData<LocalTransform>(entities[i]);
                    starts[i] = transform.Position;
                    scales[i] = transform.Scale;
                }

                em.RemoveComponent<Unity.Physics.PhysicsCollider>(entities);
                em.RemoveComponent<Unity.Physics.PhysicsVelocity>(entities);
                em.RemoveComponent<BoxRest>(entities);
                em.RemoveComponent<BoxFrozen>(entities);
                em.RemoveComponent<BoxTag>(entities); // 조각 수에 안 세고, 다시 빨리지 않는다
                em.AddComponent<BoxSold>(entities);

                var random = Random.CreateFromIndex(_seed);
                _seed += (uint)count;

                for (int i = 0; i < count; i++)
                {
                    float3 end = NearestCenter(starts[i], centers) + new float3(
                        random.NextFloat(-rules.LandingSpread, rules.LandingSpread), -rules.LandingDepth,
                        random.NextFloat(-rules.LandingSpread, rules.LandingSpread));
                    em.SetComponentData(entities[i], new BoxSold
                    {
                        Start = starts[i],
                        End = end,
                        ScaleFrom = scales[i],
                        ScaleTo = scales[i] * rules.EndScaleRatio,
                        Duration = rules.FlightTime * random.NextFloat(rules.FlightTimeRange.x, rules.FlightTimeRange.y),
                    });
                }

                sell.Money += (long)count * sell.PieceValue;
            }

            centers.Dispose();

            bool pouring = _active > 0f;
            if (count > 0 || sell.Pouring != pouring)
            {
                sell.Pouring = pouring;
                em.SetComponentData(sellEntity, sell);
            }
        }
    }
}
