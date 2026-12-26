using System.Collections.Generic;
using Unity.Collections;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>실행하지 않고 씬 뷰에서 지형 모양을 미리 본다. 저장되지 않는다.</summary>
    public static class CaveTerrainPreview
    {
        const string PreviewName = "CaveMapPreview";

        /// <summary>미리 보기를 켜 둔 상태면 지금 방 배치로 다시 그린다.</summary>
        public static void Refresh()
        {
            if (GameObject.Find(PreviewName) != null) Show();
        }

        public static void Show()
        {
            Hide();
            CaveLayout.Reload();
            float cell = CaveLayout.Cell;
            int3 dim = CaveLayout.DimFor(cell);
            var grid = new NativeArray<byte>(dim.x * dim.y * dim.z, Allocator.Persistent);
            try
            {
                CaveTool.Generate(grid, dim, cell);
                Debug.Log("지형 미리 보기에 쓴 방 배치: " + CaveLayout.Describe(CaveLayout.Rooms) + $"서명 {CaveLayout.Signature()}");
                Mesh mesh = BuildPreviewMesh(grid, dim, cell);

                var go = new GameObject(PreviewName) { hideFlags = HideFlags.DontSave };
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = go.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = new Material(Shader.Find("Sprites/Default")) { hideFlags = HideFlags.DontSave };
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                SceneView.RepaintAll();
                Debug.Log("지형 미리 보기를 켰습니다. 씬 뷰에서 확인하세요. 저장되지 않고 실행하면 사라집니다.");
            }
            finally
            {
                grid.Dispose();
            }
        }

        public static void Hide()
        {
            GameObject g;
            while ((g = GameObject.Find(PreviewName)) != null) Object.DestroyImmediate(g);
        }

        [InitializeOnLoadMethod]
        static void HookPlayMode()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.ExitingEditMode) Hide();
            };
        }

        // 지형 미리 보기 모양

        static readonly int3[] Dirs = { new int3(1, 0, 0), new int3(-1, 0, 0), new int3(0, 1, 0), new int3(0, -1, 0), new int3(0, 0, 1), new int3(0, 0, -1) };

        // 면마다 네 꼭짓점(칸의 한 모서리를 0, 반대를 1로 본 위치). 바깥에서 볼 때 반시계 방향.
        static readonly float3[][] Quads =
        {
            new[] { new float3(1, 0, 0), new float3(1, 1, 0), new float3(1, 1, 1), new float3(1, 0, 1) },
            new[] { new float3(0, 0, 1), new float3(0, 1, 1), new float3(0, 1, 0), new float3(0, 0, 0) },
            new[] { new float3(0, 1, 0), new float3(0, 1, 1), new float3(1, 1, 1), new float3(1, 1, 0) },
            new[] { new float3(0, 0, 1), new float3(0, 0, 0), new float3(1, 0, 0), new float3(1, 0, 1) },
            new[] { new float3(1, 0, 1), new float3(1, 1, 1), new float3(0, 1, 1), new float3(0, 0, 1) },
            new[] { new float3(0, 0, 0), new float3(0, 1, 0), new float3(1, 1, 0), new float3(1, 0, 0) },
        };

        static Mesh BuildPreviewMesh(NativeArray<byte> grid, int3 dim, float cell)
        {
            var vertices = new List<Vector3>();
            var colors = new List<Color>();
            var triangles = new List<int>();
            var tiers = new byte[dim.x * dim.z];
            float3 origin = new float3(-dim.x * 0.5f, 0f, -dim.z * 0.5f) * cell;

            for (int y = 0; y < dim.y; y++)
            for (int z = 0; z < dim.z; z++)
            for (int x = 0; x < dim.x; x++)
            {
                int index = x + dim.x * (z + dim.z * y);
                bool solid = grid[index] != 0;
                var c = new int3(x, y, z);

                // 바닥: 맨 아래 빈칸 밑에 바닥 면을 그린다
                if (!solid && y == 0) AddFace(vertices, colors, triangles, origin, cell, c, 2, new Color(0.08f, 0.08f, 0.1f), true);
                if (!solid) continue;

                for (int d = 0; d < 6; d++)
                {
                    int3 n = c + Dirs[d];
                    if (math.any(n < 0) || math.any(n >= dim)) continue;
                    if (grid[n.x + dim.x * (n.z + dim.z * n.y)] != 0) continue;

                    int column = x + dim.x * z;
                    if (tiers[column] == 0) tiers[column] = (byte)CaveLayout.TierOf(c, cell);
                    float3 tc = CaveLayout.TierColor(tiers[column]);
                    float shade = d == 2 ? 1f : d == 3 ? 0.55f : 0.8f;
                    AddFace(vertices, colors, triangles, origin, cell, c, d, new Color(tc.x * shade, tc.y * shade, tc.z * shade), false);
                }
            }

            var mesh = new Mesh { name = "CaveMapPreview", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        // 바닥 면(floorFace)은 칸의 윗면 모양을 y=0 높이에 그린다.
        static void AddFace(List<Vector3> vertices, List<Color> colors, List<int> triangles, float3 origin, float cell, int3 c, int dir, Color color, bool floorFace)
        {
            float3[] quad = Quads[floorFace ? 3 : dir];
            int start = vertices.Count;
            for (int i = 0; i < 4; i++)
            {
                float3 p = origin + ((float3)c + quad[i]) * cell;
                if (floorFace) p.y = 0f;
                vertices.Add(p);
                colors.Add(color);
            }

            triangles.Add(start); triangles.Add(start + 1); triangles.Add(start + 2);
            triangles.Add(start); triangles.Add(start + 2); triangles.Add(start + 3);
            if (floorFace)
            {
                // 바닥은 위에서 보이도록 반대쪽 면도 그린다
                triangles.Add(start); triangles.Add(start + 2); triangles.Add(start + 1);
                triangles.Add(start); triangles.Add(start + 3); triangles.Add(start + 2);
            }
        }
    }
}
