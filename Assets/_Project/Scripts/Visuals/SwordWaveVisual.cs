using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 날아가는 검기의 모양: 가운데가 진행 방향으로 볼록한 입체 초승달. 흰 앞날, 색이 번지는 위아래 면,
    /// 뒤로 끌리는 꼬리와 잔상으로 만들고 가산 혼합으로 빛나게 그린다.
    /// </summary>
    public sealed class SwordWaveVisual
    {
        const string ShaderPath = "Shaders/SwordWave";
        const int Segments = 32;          // 초승달을 나누는 칸 수
        const float TipSharpness = 0.9f;  // 작을수록 양 끝이 뭉툭하다

        // 단면을 도는 점: 꼬리 끝, 뒷날, 윗면, 앞날 위, 앞날, 앞날 아래, 아랫면, 뒷날.
        static readonly float[] RowHeight = { 0f, 0f, 1f, 0.45f, 0f, -0.45f, -1f, 0f };  // 반 두께의 배수
        static readonly float[] RowBack = { 1f, 1f, 0.3f, 0.08f, 0f, 0.08f, 0.3f, 1f };  // 앞뒤 길이의 배수
        static readonly float[] RowAlpha = { 0f, 0.3f, 0.45f, 0.85f, 1f, 0.6f, 0.3f, 0.3f };
        static readonly float[] RowWhite = { 0f, 0f, 0.1f, 0.8f, 1f, 0.6f, 0f, 0f };

        static readonly int ColorId = Shader.PropertyToID("_Color");
        static readonly int IntensityId = Shader.PropertyToID("_Intensity");

        /// <summary>검기 하나를 만든다. 로컬 +z가 진행 방향이다. 없앨 때는 <see cref="Remove"/>.</summary>
        public GameObject Create(in WaveShape shape, in WaveLook look)
        {
            // Resources에 둔 셰이더라 빌드에도 함께 들어간다.
            var material = new Material(Resources.Load<Shader>(ShaderPath));
            material.SetFloat(IntensityId, look.Intensity);

            var root = Part("SwordWave", Crescent(shape, look, 1f), material);
            float alpha = 1f;
            for (int i = 1; i <= look.GhostCount; i++)
            {
                alpha *= look.GhostFade;
                var ghost = Part("Ghost", Crescent(shape, look, alpha), material);
                ghost.transform.SetParent(root.transform, false);
                ghost.transform.localPosition = new Vector3(0f, 0f, -look.GhostGap * i);
            }
            return root;
        }

        /// <summary>날아간 비율(0~1)에 맞춰 터지듯 커지고, 끝에서 옅어진다.</summary>
        public void Animate(GameObject wave, in WaveLook look, float alpha, float progress)
        {
            float grow = look.PopPortion > 0f ? Mathf.Clamp01(progress / look.PopPortion) : 1f;
            float fade = look.FadePortion > 0f ? Mathf.Clamp01((1f - progress) / look.FadePortion) : 1f;
            wave.transform.localScale = Vector3.one * Mathf.Lerp(look.PopScale, 1f, grow);
            wave.GetComponent<MeshRenderer>().sharedMaterial.SetColor(ColorId, new Color(1f, 1f, 1f, alpha * fade));
        }

        public void Remove(GameObject wave)
        {
            if (wave == null) return;
            foreach (MeshFilter filter in wave.GetComponentsInChildren<MeshFilter>())
                Object.Destroy(filter.sharedMesh);
            Object.Destroy(wave.GetComponent<MeshRenderer>().sharedMaterial);
            Object.Destroy(wave);
        }

        static GameObject Part(string name, Mesh mesh, Material material)
        {
            var go = new GameObject(name);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return go;
        }

        static Mesh Crescent(in WaveShape shape, in WaveLook look, float alpha)
        {
            int rows = RowHeight.Length;
            var vertices = new Vector3[(Segments + 1) * rows];
            var colors = new Color[vertices.Length];
            var triangles = new int[Segments * (rows - 1) * 6];
            Color core = Color.Lerp(shape.Color, Color.white, look.CoreWhite);

            float seed = Random.Range(0f, 100f);      // 발마다 꼬리 모양이 다르게
            float chord = shape.Width * look.ChordRatio;
            Quaternion pitch = Quaternion.Euler(-look.Pitch, 0f, 0f);
            for (int i = 0; i <= Segments; i++)
            {
                float side = i / (float)Segments * 2f - 1f; // -1에서 1
                float body = Mathf.Pow(Mathf.Max(0f, 1f - side * side), TipSharpness); // 가운데 1, 양 끝 0
                float lead = -shape.Curve * side * side;     // 판정과 같은 앞날 곡선
                float tail = look.TrailLength * (1f + look.Ragged * (Mathf.PerlinNoise(Mathf.Abs(i - Segments / 2) * 0.35f, seed) * 2f - 1f));

                for (int r = 0; r < rows; r++)
                {
                    float behind = r == 0 ? 1f + tail : RowBack[r];
                    int v = i * rows + r;
                    vertices[v] = pitch * new Vector3(side * shape.Width * 0.5f,
                                                      RowHeight[r] * shape.Thickness * 0.5f * body,
                                                      lead - chord * body * behind);
                    Color color = Color.Lerp(shape.Color, core, RowWhite[r]);
                    color.a = RowAlpha[r] * alpha;
                    colors[v] = color;
                }
            }

            int t = 0;
            for (int i = 0; i < Segments; i++)
            for (int r = 0; r < rows - 1; r++)
            {
                int a = i * rows + r, b = a + rows;
                triangles[t++] = a; triangles[t++] = b; triangles[t++] = a + 1;
                triangles[t++] = a + 1; triangles[t++] = b; triangles[t++] = b + 1;
            }

            var mesh = new Mesh { name = "SwordWave", vertices = vertices, colors = colors, triangles = triangles };
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
