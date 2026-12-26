using System.Collections.Generic;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 눈에서 조준선 방향으로 퍼지는 흡입 범위 원뿔 (디버그 표시). 눈금 고리는 1/4, 2/4, 3/4, 끝 거리다.
    /// 선이 안 보이는 일이 없도록 얇은 띠로 그린다.
    /// </summary>
    public sealed class RangeConeVisual
    {
        readonly GameObject _root;
        readonly Mesh _fill, _lines;
        float _angle = -1f, _range = -1f;

        public RangeConeVisual(Transform camera, RuntimeResources resources)
        {
            _root = new GameObject("VacuumRange");
            _root.transform.SetParent(camera, false);
            _fill = resources.Own(new Mesh());
            _lines = resources.Own(new Mesh());
            AddPart("Fill", _fill, OverlayMesh.CreateUnlit(GameData.Visuals.ConeFillColor, true), resources);
            AddPart("Lines", _lines, OverlayMesh.CreateUnlit(GameData.Visuals.ConeLineColor, false), resources);
            _root.SetActive(false);
        }

        public void Update(bool show, float halfAngle, float range)
        {
            _root.SetActive(show);
            if (!show) return;

            if (!Mathf.Approximately(halfAngle, _angle) || !Mathf.Approximately(range, _range))
            {
                Rebuild(halfAngle, range);
                _angle = halfAngle;
                _range = range;
            }
            _root.transform.localScale = Vector3.one * range;
        }

        void AddPart(string partName, Mesh mesh, Material material, RuntimeResources resources)
        {
            var part = new GameObject(partName);
            part.transform.SetParent(_root.transform, false);
            OverlayMesh.AddRenderer(part, mesh, material, resources);
        }

        // 길이 1짜리 원뿔을 만든다. 오브젝트 크기(= 흡입 거리)를 곱하면 실제 크기가 되므로, 띠 두께는 거리로 나눠 둔다.
        void Rebuild(float halfAngle, float range)
        {
            WorldVisualRules look = GameData.Visuals;
            int Segments = look.ConeSegments, Rings = look.ConeRings, Generators = look.ConeGenerators;
            float sin = Mathf.Sin(halfAngle), cos = Mathf.Cos(halfAngle);
            float ringWidth = look.ConeRingWidth / range, lineWidth = look.ConeLineWidth / range;

            // 면: 눈에서 끝 고리까지
            var fillVertices = new List<Vector3> { Vector3.zero };
            var fillTriangles = new List<int>();
            for (int i = 0; i < Segments; i++)
            {
                float angle = i / (float)Segments * Mathf.PI * 2f;
                fillVertices.Add(new Vector3(sin * Mathf.Cos(angle), sin * Mathf.Sin(angle), cos));
            }
            for (int i = 0; i < Segments; i++)
            {
                fillTriangles.Add(0);
                fillTriangles.Add(1 + i);
                fillTriangles.Add(1 + (i + 1) % Segments);
            }

            _fill.Clear();
            _fill.SetVertices(fillVertices);
            _fill.SetTriangles(fillTriangles, 0);
            _fill.RecalculateBounds();

            // 띠: 거리 고리와 눈에서 끝까지의 선
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            for (int ring = 1; ring <= Rings; ring++)
            {
                float k = ring / (float)Rings;
                for (int i = 0; i < Segments; i++)
                {
                    float a0 = i / (float)Segments * Mathf.PI * 2f;
                    float a1 = (i + 1) / (float)Segments * Mathf.PI * 2f;
                    var radial0 = new Vector3(Mathf.Cos(a0), Mathf.Sin(a0), 0f);
                    var radial1 = new Vector3(Mathf.Cos(a1), Mathf.Sin(a1), 0f);
                    Vector3 p0 = new Vector3(sin * radial0.x, sin * radial0.y, cos) * k;
                    Vector3 p1 = new Vector3(sin * radial1.x, sin * radial1.y, cos) * k;
                    OverlayMesh.AddRibbon(vertices, triangles, p0 - radial0 * ringWidth * 0.5f, p0 + radial0 * ringWidth * 0.5f,
                        p1 - radial1 * ringWidth * 0.5f, p1 + radial1 * ringWidth * 0.5f);
                }
            }
            for (int g = 0; g < Generators; g++)
            {
                float angle = g / (float)Generators * Mathf.PI * 2f;
                var tangent = new Vector3(-Mathf.Sin(angle), Mathf.Cos(angle), 0f);
                Vector3 end = new Vector3(sin * Mathf.Cos(angle), sin * Mathf.Sin(angle), cos);
                OverlayMesh.AddRibbon(vertices, triangles, -tangent * lineWidth * 0.5f, tangent * lineWidth * 0.5f,
                    end - tangent * lineWidth * 0.5f, end + tangent * lineWidth * 0.5f);
            }

            _lines.Clear();
            _lines.SetVertices(vertices);
            _lines.SetTriangles(triangles, 0);
            _lines.RecalculateBounds();
        }
    }
}
