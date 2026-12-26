using Unity.Entities;
using Unity.Mathematics;
using Unity.Rendering;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 박스 프리팹에 붙인다. 충돌체와 물리 컴포넌트는 BoxCollider + Rigidbody를 Unity Physics가 굽고,
    /// 렌더링은 Entities Graphics가 굽는다. 여기서는 조각이 쓰는 컴포넌트만 더한다.
    /// </summary>
    public class BoxPrefabAuthoring : MonoBehaviour
    {
        class Baker : Baker<BoxPrefabAuthoring>
        {
            public override void Bake(BoxPrefabAuthoring authoring)
            {
                var entity = GetEntity(TransformUsageFlags.Dynamic);
                AddComponent<BoxTag>(entity);
                AddComponent<BoxRest>(entity);
                AddComponent<BoxSettled>(entity);
                SetComponentEnabled<BoxSettled>(entity, false);
                AddComponent<BoxDelete>(entity);
                SetComponentEnabled<BoxDelete>(entity, false);
                AddComponent<BoxWake>(entity);
                SetComponentEnabled<BoxWake>(entity, false);
                AddComponent(entity, new URPMaterialPropertyBaseColor { Value = new float4(1f) });
            }
        }
    }
}
