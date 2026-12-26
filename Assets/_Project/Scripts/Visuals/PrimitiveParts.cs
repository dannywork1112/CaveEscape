using UnityEngine;

namespace CaveEscape
{
    /// <summary>기본 도형으로 만드는 임시 모델 부품.</summary>
    public static class PrimitiveParts
    {
        // 빌드에서는 기본 도형에 URP가 그리지 못하는 Standard 재질이 붙을 수 있어 재질을 직접 지정한다
        const string LitShader = "Universal Render Pipeline/Lit";

        /// <summary>충돌체와 그림자가 없는 도형 하나를 parent 아래에 만든다. 재질은 resources가 해제한다.</summary>
        public static Transform Create(PrimitiveType type, Transform parent, Color color, RuntimeResources resources)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            Object.Destroy(part.GetComponent<Collider>());
            part.transform.SetParent(parent, false);
            Renderer renderer = part.GetComponent<Renderer>();
            Material material = resources.Own(new Material(Shader.Find(LitShader)));
            material.color = color;
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return part.transform;
        }

        public static Transform Box(Transform parent, Vector3 position, Vector3 scale, Color color, RuntimeResources resources)
        {
            Transform part = Create(PrimitiveType.Cube, parent, color, resources);
            part.localPosition = position;
            part.localScale = scale;
            return part;
        }
    }
}
