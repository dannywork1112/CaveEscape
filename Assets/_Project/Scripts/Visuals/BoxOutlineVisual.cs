using System.Collections.Generic;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>흡입 범위 안 조각의 윤곽선 (디버그 표시). 다른 조각이나 지형 뒤에서도 보인다.</summary>
    public sealed class BoxOutlineVisual
    {
        readonly GameObject _root;
        readonly Mesh _mesh;
        readonly DigEcs _ecs;
        readonly List<Vector3> _vertices = new();
        readonly List<int> _triangles = new();

        public BoxOutlineVisual(DigEcs ecs, RuntimeResources resources)
        {
            _ecs = ecs;
            _root = new GameObject("BoxesInRange");
            _mesh = OverlayMesh.CreateDynamicMesh(resources);
            // 범위 안 조각은 가려져도 같은 세기로 보인다
            OverlayMesh.AddRenderer(_root, _mesh, OverlayMesh.CreateOutline(GameData.Visuals.PieceOutlineColor, 1f), resources);
            _root.SetActive(false);
        }

        public void Update(bool show, Vector3 camera)
        {
            if (!show || _ecs.Vacuum.IsEmptyIgnoreFilter)
            {
                _root.SetActive(false);
                return;
            }

            EntityManager em = _ecs.World.EntityManager;
            Unity.Entities.Entity tank = _ecs.Vacuum.GetSingletonEntity();
            if (!em.HasBuffer<RangePiece>(tank))
            {
                _root.SetActive(false);
                return;
            }

            DynamicBuffer<RangePiece> pieces = em.GetBuffer<RangePiece>(tank, true);
            _vertices.Clear();
            _triangles.Clear();

            for (int n = 0; n < pieces.Length; n++)
            {
                RangePiece piece = pieces[n];
                float half = piece.Scale * 0.5f * GameData.Visuals.PieceOutlineScale; // 살짝 크게 그려서 조각 면에 붙어 보이지 않게 한다
                float width = Mathf.Max(GameData.Visuals.PieceOutlineMinWidth, piece.Scale * GameData.Visuals.PieceOutlineWidth);

                for (int i = 0; i < 8; i++)
                for (int bit = 0; bit < 3; bit++)
                {
                    if ((i & (1 << bit)) != 0) continue;
                    float3 a = piece.Position + math.rotate(piece.Rotation, OverlayMesh.Corner(i) * half);
                    float3 b = piece.Position + math.rotate(piece.Rotation, OverlayMesh.Corner(i | (1 << bit)) * half);
                    OverlayMesh.AddLine(_vertices, _triangles, a, b, camera, width);
                }
            }

            _mesh.Clear();
            _mesh.SetVertices(_vertices);
            _mesh.SetTriangles(_triangles, 0);
            _mesh.bounds = new Bounds(camera, Vector3.one * 200f); // 항상 그리도록 넉넉한 범위
            _root.SetActive(_vertices.Count > 0);
        }
    }
}
