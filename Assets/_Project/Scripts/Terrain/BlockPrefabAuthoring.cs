using Unity.Entities;
using Unity.Mathematics;
using Unity.Rendering;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>블록 프리팹에 붙인다. BoxCollider만 있고 Rigidbody가 없어서 정적 충돌체로 구워진다.</summary>
    public class BlockPrefabAuthoring : MonoBehaviour
    {
        /// <summary>인스펙터 값을 ECS 컴포넌트로 굽는다.</summary>
        class Baker : Baker<BlockPrefabAuthoring>
        {
            public override void Bake(BlockPrefabAuthoring authoring)
            {
                var entity = GetEntity(TransformUsageFlags.Dynamic);
                AddComponent<VoxelBlock>(entity);
                AddComponent(entity, new URPMaterialPropertyBaseColor { Value = new float4(1f) });
            }
        }
    }
}
