using UnityEngine;

namespace CaveEscape
{
    /// <summary>장식에 쓰는 뾰족한 기둥 모양.</summary>
    public static class SpikeMesh
    {
        /// <summary>밑면 지름 1, 높이 1인 뾰족한 기둥. 평평한 면으로 나뉘어 각이 진다.</summary>
        public static Mesh Create(int sides)
        {
            var vertices = new Vector3[sides * 3 + sides * 3];
            var triangles = new int[sides * 3 + sides * 3];
            var apex = new Vector3(0f, 1f, 0f);
            var down = new Vector3(0f, 0f, 0f);
            for (int i = 0; i < sides; i++)
            {
                float a0 = Mathf.PI * 2f * i / sides, a1 = Mathf.PI * 2f * (i + 1) / sides;
                var p0 = new Vector3(Mathf.Cos(a0) * 0.5f, 0f, Mathf.Sin(a0) * 0.5f);
                var p1 = new Vector3(Mathf.Cos(a1) * 0.5f, 0f, Mathf.Sin(a1) * 0.5f);

                // 바깥을 향한 면: 법선이 바깥쪽이 되도록 감는 방향을 맞춘다
                Vector3 outward = (p0 + p1) * 0.5f;
                if (Vector3.Dot(Vector3.Cross(p0 - apex, p1 - apex), outward) < 0f) { Vector3 s = p0; p0 = p1; p1 = s; }
                vertices[i * 3] = apex;
                vertices[i * 3 + 1] = p0;
                vertices[i * 3 + 2] = p1;
                triangles[i * 3] = i * 3;
                triangles[i * 3 + 1] = i * 3 + 1;
                triangles[i * 3 + 2] = i * 3 + 2;

                // 밑면(아래를 향함)
                int b = sides * 3 + i * 3;
                Vector3 q0 = new Vector3(Mathf.Cos(a0) * 0.5f, 0f, Mathf.Sin(a0) * 0.5f), q1 = new Vector3(Mathf.Cos(a1) * 0.5f, 0f, Mathf.Sin(a1) * 0.5f);
                if (Vector3.Dot(Vector3.Cross(q0 - down, q1 - down), Vector3.down) < 0f) { Vector3 s = q0; q0 = q1; q1 = s; }
                vertices[b] = down;
                vertices[b + 1] = q0;
                vertices[b + 2] = q1;
                triangles[b] = b;
                triangles[b + 1] = b + 1;
                triangles[b + 2] = b + 2;
            }

            var mesh = new Mesh { name = "Spike" + sides, vertices = vertices, triangles = triangles };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
