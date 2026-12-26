using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>화면 쪽 코드가 ECS 월드를 읽고 쓰는 통로. 쿼리를 한곳에 모은다.</summary>
    public sealed class DigEcs : ISkillTerrain
    {
        public World World { get; }
        public EntityQuery Voxel { get; }
        public EntityQuery Box { get; }
        public EntityQuery Settings { get; }
        public EntityQuery Step { get; }
        public EntityQuery Debris { get; }
        public EntityQuery Grid { get; }
        public EntityQuery Vacuum { get; }
        public EntityQuery PhysicsWorld { get; }
        public EntityQuery Sell { get; }
        public EntityQuery Bridge { get; }

        public DigEcs(World world)
        {
            World = world;
            EntityManager em = world.EntityManager;
            Voxel = em.CreateEntityQuery(typeof(VoxelCommand));
            Box = em.CreateEntityQuery(typeof(BoxCommand));
            Settings = em.CreateEntityQuery(typeof(BoxSettings));
            Step = em.CreateEntityQuery(typeof(Unity.Physics.PhysicsStep));
            Debris = em.CreateEntityQuery(typeof(BoxTag));
            Grid = em.CreateEntityQuery(typeof(VoxelGrid));
            Vacuum = em.CreateEntityQuery(typeof(VoxelVacuum));
            PhysicsWorld = em.CreateEntityQuery(typeof(Unity.Physics.PhysicsWorldSingleton));
            Sell = em.CreateEntityQuery(typeof(VoxelSell));
            Bridge = em.CreateEntityQuery(typeof(VoxelFeedback));
        }

        public bool IsAlive => World != null && World.IsCreated;

        /// <summary>명령을 주고받을 싱글턴이 모두 준비되었는가.</summary>
        public bool IsReady => !Voxel.IsEmptyIgnoreFilter && !Settings.IsEmptyIgnoreFilter && !Step.IsEmptyIgnoreFilter && HasBridge;

        /// <summary>타격 요청과 결과를 주고받는 엔티티가 있는가.</summary>
        public bool HasBridge => IsAlive && !Bridge.IsEmptyIgnoreFilter;

        /// <summary>VoxelSystem이 남긴 마지막 타격 결과.</summary>
        public VoxelFeedback Feedback => Bridge.GetSingleton<VoxelFeedback>();

        // 버퍼는 구조 변경이 일어나면 무효가 되므로 보관하지 말고 쓸 때마다 다시 받는다.
        public DynamicBuffer<WaveHit> WaveHits => World.EntityManager.GetBuffer<WaveHit>(Bridge.GetSingletonEntity());
        public DynamicBuffer<ChainCell> ChainCells => World.EntityManager.GetBuffer<ChainCell>(Bridge.GetSingletonEntity());

        public DynamicBuffer<SavedTerrainCell> SavedTerrain => World.EntityManager.GetBuffer<SavedTerrainCell>(Bridge.GetSingletonEntity());

        public void SetWaveDirection(float3 direction) =>
            World.EntityManager.SetComponentData(Bridge.GetSingletonEntity(), new VoxelWave { Direction = direction });

        public void SetChainDirection(float3 direction)
        {
            var owner = Bridge.GetSingletonEntity();
            VoxelChain chain = World.EntityManager.GetComponentData<VoxelChain>(owner);
            chain.Direction = direction;
            World.EntityManager.SetComponentData(owner, chain);
        }

        public void SetChainLast(bool last)
        {
            var owner = Bridge.GetSingletonEntity();
            VoxelChain chain = World.EntityManager.GetComponentData<VoxelChain>(owner);
            chain.Last = last;
            World.EntityManager.SetComponentData(owner, chain);
        }

        /// <summary>만들어진 지형이 있으면 돌려준다.</summary>
        public bool TryGetGrid(out VoxelGrid grid)
        {
            grid = default;
            if (Grid.IsEmptyIgnoreFilter) return false;
            grid = Grid.GetSingleton<VoxelGrid>();
            return grid.Cells.IsCreated;
        }

        /// <summary>고정 물리 스텝과 솔버 값을 적용한다.</summary>
        public void ApplyPhysics(PhysicsTuning tuning)
        {
            BoxSettings settings = Settings.GetSingleton<BoxSettings>();
            World.GetExistingSystemManaged<FixedStepSimulationSystemGroup>().Timestep = settings.TimeStep;
            Time.maximumDeltaTime = settings.TimeStep;

            var step = Step.GetSingleton<Unity.Physics.PhysicsStep>();
            step.Gravity = new float3(0f, -tuning.Gravity, 0f);
            step.SubstepCount = tuning.Substeps;
            step.SolverIterationCount = tuning.SolverIterations;
            step.SolverStabilizationHeuristicSettings =
                new Unity.Physics.Solver.StabilizationHeuristicSettings { EnableSolverStabilization = true };
            step.MaxDynamicDepenetrationVelocity = tuning.MaxPushOut;
            Step.SetSingleton(step);
        }
    }
}
