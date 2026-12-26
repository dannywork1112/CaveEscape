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
    /// <summary>
    /// 지형은 격자 데이터(한 칸 크기는 <see cref="CaveTerrainRules.Cell"/>)로 들고, 공기와 닿는 겉면 블록만 엔티티로 만든다.
    /// 안쪽 블록은 파서 드러날 때 생기므로 그리기와 충돌 비용이 겉넓이에만 비례한다.
    /// 때린 블록은 동적 조각(BoxTag)으로 바뀌고, 조각의 굳히기는 BoxFreezeSystem이 맡는다.
    /// </summary>
    [UpdateInGroup(typeof(BeforePhysicsSystemGroup))]
    [UpdateBefore(typeof(BoxCommandSystem))]
    public partial struct VoxelSystem : ISystem
    {
        static TerrainRules Rules => GameData.TerrainRules;

        NativeArray<byte> _grid;
        NativeArray<EcsEntity> _entities; // 칸마다 겉면 블록 엔티티 (없으면 Null)
        NativeQueue<int> _falling;
        NativeList<int> _chainRemoved; // 연쇄 채굴로 지금까지 깬 칸 (마지막 물결에서 받침을 한 번만 확인한다)
        EcsEntity _bridge; // 화면 코드와 타격 요청·결과를 주고받는 엔티티
        NativeHashMap<int, float> _damage; // 동굴 벽 칸마다 쌓인 피해(1이 되면 깨진다). 맞은 적 없는 칸은 없다
        int3 _dim;
        int _shape;
        float _cell, _blockScale; // Build에서 정해진다
        int _version;
        EntityQuery _blocks, _unbaked, _baked, _bakedInfo, _debris, _wake;
        bool _bakedTried; // 서브씬에 미리 구운 블록은 처음 만들 때 한 번만 쓴다

        public void OnCreate(ref SystemState state)
        {
            _falling = new NativeQueue<int>(Allocator.Persistent);
            _chainRemoved = new NativeList<int>(Allocator.Persistent);
            _bridge = state.EntityManager.CreateEntity(typeof(VoxelFeedback), typeof(VoxelWave), typeof(VoxelChain));
            state.EntityManager.AddBuffer<WaveHit>(_bridge);
            state.EntityManager.AddBuffer<ChainCell>(_bridge);
            state.EntityManager.AddBuffer<SavedTerrainCell>(_bridge);
            _damage = new NativeHashMap<int, float>(256, Allocator.Persistent);
            _blocks = SystemAPI.QueryBuilder().WithAll<VoxelBlock>().Build();
            _unbaked = SystemAPI.QueryBuilder().WithAll<VoxelBlock>().WithNone<CaveBlockIndex>().Build();
            _baked = SystemAPI.QueryBuilder().WithAll<VoxelBlock, CaveBlockIndex>().Build();
            _bakedInfo = SystemAPI.QueryBuilder().WithAll<CaveBakedBlocks>().Build();
            _debris = SystemAPI.QueryBuilder().WithAll<BoxTag>().Build();
            _wake = SystemAPI.QueryBuilder().WithAll<BoxFrozen, BoxWake>().Build();
            state.RequireForUpdate<VoxelSettings>();
            state.RequireForUpdate<BoxSettings>();
        }

        public void OnDestroy(ref SystemState state)
        {
            // 해제할 배열을 가리키는 격자 싱글톤을 먼저 떼어, 읽는 쪽이 해제된 메모리를 보지 않게 한다.
            state.CompleteDependency();
            EntityQuery published = state.EntityManager.CreateEntityQuery(typeof(VoxelGrid));
            state.EntityManager.RemoveComponent<VoxelGrid>(published);

            _falling.Dispose();
            if (_chainRemoved.IsCreated) _chainRemoved.Dispose();
            if (_damage.IsCreated) _damage.Dispose();
            if (_grid.IsCreated) _grid.Dispose();
            if (_entities.IsCreated) _entities.Dispose();
        }

        public void OnUpdate(ref SystemState state)
        {
            VoxelSettings settings = SystemAPI.GetSingleton<VoxelSettings>();
            BoxSettings box = SystemAPI.GetSingleton<BoxSettings>();
            VoxelCommand command = SystemAPI.GetSingleton<VoxelCommand>();

            VoxelCommand next = command;
            next.Hit = false;
            next.Rebuild = TerrainShape.None;
            SystemAPI.SetSingleton(next);

            EntityManager em = state.EntityManager;

            if (command.Rebuild != TerrainShape.None)
            {
                Build(em, settings.BlockPrefab, command.Rebuild, math.clamp(command.CellSize, Rules.CellSizeRange.x, Rules.CellSizeRange.y));

                // 컨트롤러가 읽을 수 있게 격자를 싱글톤으로 내놓는다.
                EcsEntity owner = SystemAPI.GetSingletonEntity<VoxelSettings>();
                if (!em.HasComponent<VoxelGrid>(owner)) em.AddComponent<VoxelGrid>(owner);
                em.SetComponentData(owner, new VoxelGrid { Cells = _grid, Dim = _dim, Shape = _shape, Cell = _cell, Version = ++_version });
                return;
            }

            if (!_grid.IsCreated) return;

            // 검기를 먼저 처리한다. 같은 때에 평타가 있으면 평타의 소리와 멈춤이 남는다.
            if (em.GetBuffer<WaveHit>(_bridge).Length > 0) Wave(ref state, settings, box, command);
            if (command.Hit) Hit(ref state, settings, box, command);
            if (em.GetBuffer<ChainCell>(_bridge).Length > 0) Chain(ref state, settings, box, command);
            if (_falling.Count > 0) Fall(ref state, settings, box, command);
        }
    }
}
