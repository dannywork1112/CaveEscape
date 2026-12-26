using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Rendering;
using Unity.Transforms;
using UnityEngine;
using EcsEntity = Unity.Entities.Entity;

namespace CaveEscape
{
    /// <summary>
    /// 서브씬을 구울 때 동굴의 겉면 블록 엔티티를 만든다. 렌더링 쪽 후처리가 끝난 맨 마지막에 돌려서,
    /// 프리팹 엔티티에 그리기 컴포넌트가 다 붙은 뒤에 복제하게 한다.
    /// </summary>
    [WorldSystemFilter(WorldSystemFilterFlags.BakingSystem)]
    [UpdateInGroup(typeof(PostBakingSystemGroup), OrderLast = true)]
    public partial class CaveBlocksBakingSystem : SystemBase
    {
        protected override void OnUpdate()
        {
            CaveLayout.Reload(); // 방 배치 파일이 바뀌었을 수 있으므로 다시 읽는다
            EntityManager em = EntityManager;
            EntityQuery requests = GetEntityQuery(ComponentType.ReadOnly<CaveBlocksRequest>());
            if (requests.IsEmptyIgnoreFilter) return;

            // 다시 구울 때 예전 결과가 남아 겹치지 않게 먼저 지운다.
            em.DestroyEntity(GetEntityQuery(ComponentType.ReadOnly<CaveBlockIndex>()));
            em.DestroyEntity(GetEntityQuery(ComponentType.ReadOnly<CaveBakedBlocks>()));

            NativeArray<EcsEntity> owners = requests.ToEntityArray(Allocator.Temp);
            EcsEntity prefab = em.GetComponentData<CaveBlocksRequest>(owners[0]).Prefab;
            if (!em.HasComponent<LocalTransform>(prefab))
            {
                Debug.LogError("동굴 블록 굽기: 블록 프리팹에 LocalTransform이 없어 건너뜁니다.");
                return;
            }

            float cell = CaveLayout.Cell;
            int3 dim = CaveLayout.DimFor(cell);
            int length = dim.x * dim.y * dim.z;
            float scale = em.GetComponentData<LocalTransform>(prefab).Scale * cell;
            float3 origin = new float3(-dim.x * 0.5f, 0f, -dim.z * 0.5f) * cell;

            var grid = new NativeArray<byte>(length, Allocator.Temp);
            CaveTool.Load(grid, dim, cell);

            // 공기와 닿는 칸만 고른다. 런타임의 VoxelSystem.Exposed(동굴)와 같은 규칙이다.
            var surface = new NativeList<int>(1 << 18, Allocator.Temp);
            int layer = dim.x * dim.z;
            for (int i = 0; i < length; i++)
            {
                if (grid[i] == 0) continue;

                int x = i % dim.x, z = i / dim.x % dim.z, y = i / layer;
                bool exposed = false;
                for (int side = 0; side < 6 && !exposed; side++)
                {
                    int3 n = new int3(x, y, z) + VoxelFaces.Offset(side);
                    if (n.y < 0) continue;
                    if (math.any(n < 0) || math.any(n >= dim)) continue;
                    if (grid[n.x + dim.x * (n.z + dim.z * n.y)] == 0) exposed = true;
                }

                if (exposed) surface.Add(i);
            }

            NativeArray<EcsEntity> blocks = em.Instantiate(prefab, surface.Length, Allocator.Temp);
            // 프리팹을 복제하면 프리팹의 EntityGuid까지 같이 복사되어 서로 겹친다(DuplicateEntityGuidException). 복제본에서는 뺀다.
            em.RemoveComponent<EntityGuid>(blocks);
            em.AddComponent<CaveBlockIndex>(blocks);
            for (int k = 0; k < blocks.Length; k++)
            {
                int i = surface[k];
                var c = new int3(i % dim.x, i / layer, i / dim.x % dim.z);
                em.SetComponentData(blocks[k], LocalTransform.FromPositionRotationScale(origin + ((float3)c + 0.5f) * cell, quaternion.identity, scale));
                em.SetComponentData(blocks[k], new URPMaterialPropertyBaseColor { Value = VoxelColors.Cave(c, i, cell) });
                em.SetComponentData(blocks[k], new CaveBlockIndex { Index = i });
            }

            EcsEntity info = em.CreateEntity(typeof(CaveBakedBlocks));
            em.SetComponentData(info, new CaveBakedBlocks { Signature = CaveLayout.Signature(), Dim = dim, Cell = cell, Count = blocks.Length });

            Debug.Log($"동굴 블록 굽기: 겉면 블록 {blocks.Length}개를 서브씬에 넣었습니다. 방 배치 {CaveLayout.Describe(CaveLayout.Rooms)}");
        }
    }
}
