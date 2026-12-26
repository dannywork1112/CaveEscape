using Unity.Entities;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>서브씬에 BoxStressAuthoring과 함께 하나 둔다.</summary>
    public class VoxelAuthoring : MonoBehaviour
    {
        public GameObject BlockPrefab;

        /// <summary>인스펙터 값을 ECS 컴포넌트로 굽는다.</summary>
        class Baker : Baker<VoxelAuthoring>
        {
            public override void Bake(VoxelAuthoring a)
            {
                if (a.BlockPrefab == null) return;

                var entity = GetEntity(TransformUsageFlags.None);
                AddComponent(entity, new VoxelSettings { BlockPrefab = GetEntity(a.BlockPrefab, TransformUsageFlags.Dynamic) });
                // 처음부터 동굴을 만든다.
                AddComponent(entity, new VoxelCommand { Rebuild = TerrainShape.Cave, CellSize = CaveLayout.Cell });
            }
        }
    }
}
