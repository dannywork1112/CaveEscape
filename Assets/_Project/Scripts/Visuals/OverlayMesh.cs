using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace CaveEscape
{
    /// <summary>선과 면을 코드로 그리는 데 쓰는 메시·재질 도구.</summary>
    public static class OverlayMesh
    {
        const string OutlineShader = "CaveEscape/OverlayOutline";

        public static Material CreateUnlit(Color color, bool transparent)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
            {
                Debug.LogWarning("Universal Render Pipeline/Unlit 셰이더를 찾지 못해 대체 셰이더로 그립니다.");
                shader = Shader.Find("Sprites/Default");
            }

            var material = new Material(shader);
            material.SetColor("_BaseColor", color);
            material.color = color;
            material.SetFloat("_Cull", 0f); // 양면
            if (transparent)
            {
                material.SetFloat("_Surface", 1f);
                material.SetFloat("_Blend", 0f);
                material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                material.SetFloat("_ZWrite", 0f);
                material.SetOverrideTag("RenderType", "Transparent");
                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.renderQueue = 3000;
            }
            else material.renderQueue = 2500;
            return material;
        }

        /// <summary>깊이를 무시하는 선 재질. 가려진 부분은 occludedAlpha 세기로 보인다.</summary>
        public static Material CreateOutline(Color color, float occludedAlpha)
        {
            Shader shader = Shader.Find(OutlineShader);
            if (shader == null)
            {
                Debug.LogWarning(OutlineShader + " 셰이더를 찾지 못해 일반 재질로 그립니다. 가려질 수 있습니다.");
                return CreateUnlit(color, false);
            }

            var material = new Material(shader);
            material.SetColor("_BaseColor", color);
            material.SetFloat("_OccludedAlpha", occludedAlpha);
            return material;
        }

        public static Mesh CreateDynamicMesh(RuntimeResources resources)
        {
            Mesh mesh = resources.Own(new Mesh { indexFormat = IndexFormat.UInt32 });
            mesh.MarkDynamic();
            return mesh;
        }

        /// <summary>메시와 재질을 그리는 렌더러를 붙인다. 재질은 resources가 해제한다.</summary>
        public static void AddRenderer(GameObject go, Mesh mesh, Material material, RuntimeResources resources)
        {
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = resources.Own(material);
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        /// <summary>정육면체의 index번째 꼭짓점 (-1 또는 1).</summary>
        public static float3 Corner(int index) =>
            new float3((index & 1) * 2 - 1, ((index >> 1) & 1) * 2 - 1, ((index >> 2) & 1) * 2 - 1);

        /// <summary>두 변을 잇는 띠 하나를 더한다.</summary>
        public static void AddRibbon(List<Vector3> vertices, List<int> triangles, Vector3 a0, Vector3 a1, Vector3 b0, Vector3 b1)
        {
            int start = vertices.Count;
            vertices.Add(a0);
            vertices.Add(a1);
            vertices.Add(b1);
            vertices.Add(b0);
            triangles.Add(start); triangles.Add(start + 1); triangles.Add(start + 2);
            triangles.Add(start); triangles.Add(start + 2); triangles.Add(start + 3);
        }

        /// <summary>카메라를 마주 보는 얇은 띠로 선 하나를 더한다.</summary>
        public static void AddLine(List<Vector3> vertices, List<int> triangles, float3 a, float3 b, Vector3 camera, float width)
        {
            float3 side = math.normalizesafe(math.cross(b - a, (float3)camera - (a + b) * 0.5f)) * (width * 0.5f);
            AddRibbon(vertices, triangles, a - side, a + side, b - side, b + side);
        }
    }
}
