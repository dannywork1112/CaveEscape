using System.Collections.Generic;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>이번 타격에 부서질 겉면 블록을 선으로 그린다. 조준한 블록은 노랑이고 더 굵다.</summary>
    public sealed class StrikeOutlineVisual
    {
        readonly StrikeOutlineSettings _settings;
        readonly GameObject _object, _targetObject;
        readonly Mesh _mesh, _targetMesh;
        readonly List<Vector3> _vertices = new();
        readonly List<int> _triangles = new();
        readonly List<Vector3> _targetVertices = new();
        readonly List<int> _targetTriangles = new();
        readonly List<int3> _cells = new();

        public StrikeOutlineVisual(StrikeOutlineSettings settings, RuntimeResources resources)
        {
            _settings = settings;
            _object = Create("StrikeRange", GameData.Visuals.StrikeRangeColor, GameData.Visuals.StrikeRangeHiddenAlpha, resources, out _mesh);
            _targetObject = Create("StrikeTarget", GameData.Visuals.StrikeTargetColor, GameData.Visuals.StrikeTargetHiddenAlpha, resources, out _targetMesh);
        }

        public void Hide()
        {
            _object.SetActive(false);
            _targetObject.SetActive(false);
        }

        /// <summary>조준한 곳을 그린다. 닿는 블록이 있으면 true.</summary>
        public bool Show(in VoxelGrid grid, Ray ray, float range, in StrikeValues strike, Vector3 camera)
        {
            Hide();
            float3 direction = math.normalizesafe((float3)ray.direction);
            if (!grid.TryStrike(ray.origin, direction, range, out VoxelStrike hit)) return false;

            _vertices.Clear();
            _triangles.Clear();
            _targetVertices.Clear();
            _targetTriangles.Clear();

            float half = grid.Cell * 0.5f * GameData.Visuals.StrikeOutlineScale; // 살짝 크게 그려서 블록 면과 겹쳐 깜빡이지 않게 한다
            float width = Mathf.Max(GameData.Visuals.StrikeMinWidth, grid.Cell * _settings.LineWidth);

            _cells.Clear();
            float targetAlong = math.dot(grid.CenterOf(hit.Cell), direction);
            var targets = new NativeList<int3>(Allocator.Temp);
            if (strike.Blocks > 0) grid.StrikeBlocks(hit, direction, strike.Blocks, strike.Layers, targets);
            else
            {
                grid.StrikeBounds(hit, direction, strike.Radius, strike.Depth, strike.FrontReach, out int3 min, out int3 max);
                for (int y = min.y; y <= max.y; y++)
                for (int z = min.z; z <= max.z; z++)
                for (int x = min.x; x <= max.x; x++)
                    if (grid.InStrike(new int3(x, y, z), hit, direction, strike.Radius, strike.Depth, strike.FrontReach)) targets.Add(new int3(x, y, z));
            }

            for (int t = 0; t < targets.Length; t++)
            {
                int3 c = targets[t];

                // 겉면에 드러난 블록만 그린다. 안쪽에 묻힌 블록까지 그리면 화면이 선으로 가득 찬다.
                bool exposed = false;
                for (int side = 0; side < 6 && !exposed; side++) exposed = !grid.IsSolid(c + VoxelFaces.Offset(side));
                if (!exposed) continue;
                _cells.Add(c);
            }

            for (int n = 0; n < _cells.Count; n++)
            {
                int3 c = _cells[n];
                bool target = math.all(c == hit.Cell);
                float3 center = grid.CenterOf(c);

                if (target) continue; // 조준한 블록은 목록과 상관없이 아래에서 따로 그린다

                // 조준한 블록에서 시선 방향으로 몇 칸 떨어졌는지 센다(앞뒤 모두). 정해진 칸수 이상 떨어진 블록은 그리지 않는다.
                if (!target && _settings.ShowCells > 0 && math.abs(math.dot(center, direction) - targetAlong) / grid.Cell >= _settings.ShowCells - 0.01f) continue;

                if (_settings.FrontOnly)
                {
                    // 카메라를 향한 겉면의 테두리만 그린다. 뒤쪽 안쪽 선은 보이지 않는다.
                    for (int side = 0; side < 6; side++)
                    {
                        int3 offset = VoxelFaces.Offset(side);
                        if (grid.IsSolid(c + offset)) continue;

                        float3 normal = offset;
                        if (math.dot(normal, (float3)camera - center) <= 0f) continue;

                        AddFaceLines(_vertices, _triangles, center, normal, half, camera, width);
                    }
                    continue;
                }

                for (int i = 0; i < 8; i++)
                {
                    for (int bit = 0; bit < 3; bit++)
                    {
                        if ((i & (1 << bit)) != 0) continue;
                        float3 a = center + OverlayMesh.Corner(i) * half;
                        float3 b = center + OverlayMesh.Corner(i | (1 << bit)) * half;
                        OverlayMesh.AddLine(_vertices, _triangles, a, b, camera, width);
                    }
                }
            }

            // 조준한 블록: 블록 전체를 노랑으로 그린다. 앞면만 그리는 모드에서는 카메라 쪽에서 보이는 변만 그려서
            // 상자 뒤쪽 안쪽 선은 빠진다. 목록이나 겉면 판정에 걸리지 않아서 항상 그려진다.
            {
                float3 center = grid.CenterOf(hit.Cell);
                float3 toCamera = (float3)camera - center;
                for (int i = 0; i < 8; i++)
                for (int bit = 0; bit < 3; bit++)
                {
                    if ((i & (1 << bit)) != 0) continue;
                    if (_settings.FrontOnly)
                    {
                        // 이 변에 닿은 두 면 가운데 하나라도 카메라를 향하면 그린다.
                        int o1 = (bit + 1) % 3, o2 = (bit + 2) % 3;
                        float s1 = ((i >> o1) & 1) * 2 - 1, s2 = ((i >> o2) & 1) * 2 - 1;
                        if (s1 * toCamera[o1] <= 0f && s2 * toCamera[o2] <= 0f) continue;
                    }
                    OverlayMesh.AddLine(_targetVertices, _targetTriangles, center + OverlayMesh.Corner(i) * half,
                        center + OverlayMesh.Corner(i | (1 << bit)) * half, camera, width * _settings.TargetThickness);
                }
            }

            Apply(_mesh, _vertices, _triangles, _object, camera);
            Apply(_targetMesh, _targetVertices, _targetTriangles, _targetObject, camera);
            return true;
        }

        static GameObject Create(string objectName, Color color, float occludedAlpha, RuntimeResources resources, out Mesh mesh)
        {
            var go = new GameObject(objectName);
            mesh = OverlayMesh.CreateDynamicMesh(resources);
            OverlayMesh.AddRenderer(go, mesh, OverlayMesh.CreateOutline(color, occludedAlpha), resources);
            go.SetActive(false);
            return go;
        }

        static void Apply(Mesh mesh, List<Vector3> vertices, List<int> triangles, GameObject go, Vector3 camera)
        {
            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.bounds = new Bounds(camera, Vector3.one * 400f); // 항상 그리도록 넉넉한 범위
            go.SetActive(vertices.Count > 0);
        }

        /// <summary>블록 한 면의 네 변을 선으로 그린다.</summary>
        static void AddFaceLines(List<Vector3> vertices, List<int> triangles,
            float3 center, float3 normal, float half, Vector3 camera, float width)
        {
            float3 u = math.abs(normal.y) > 0.5f ? new float3(1f, 0f, 0f) : new float3(0f, 1f, 0f);
            float3 v = math.cross(normal, u);
            float3 face = center + normal * half;

            float3 p00 = face - u * half - v * half;
            float3 p10 = face + u * half - v * half;
            float3 p11 = face + u * half + v * half;
            float3 p01 = face - u * half + v * half;
            OverlayMesh.AddLine(vertices, triangles, p00, p10, camera, width);
            OverlayMesh.AddLine(vertices, triangles, p10, p11, camera, width);
            OverlayMesh.AddLine(vertices, triangles, p11, p01, camera, width);
            OverlayMesh.AddLine(vertices, triangles, p01, p00, camera, width);
        }
    }
}
