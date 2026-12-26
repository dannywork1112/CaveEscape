using UnityEngine;

namespace CaveEscape
{
    /// <summary>화면 덮개에 쓰는 테두리 광채, 충격파 고리, 속도선 텍스처.</summary>
    public sealed class ScreenTextures
    {
        public Texture2D Edge { get; }
        public Texture2D Ring { get; }
        public Texture2D Speed { get; }

        public ScreenTextures(RuntimeResources resources)
        {
            // 가장자리가 짙은 테두리 광채, 속이 비는 충격파 고리
            const int Size = 128;
            Texture2D edgeTex = resources.Own(new Texture2D(Size, Size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp });
            Texture2D ringTex = resources.Own(new Texture2D(Size, Size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp });
            var edge = new Color[Size * Size];
            var ring = new Color[Size * Size];
            for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
            {
                float dx = (x + 0.5f) / Size * 2f - 1f, dy = (y + 0.5f) / Size * 2f - 1f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float e = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.35f, 1.15f, r));
                edge[x + Size * y] = new Color(1f, 1f, 1f, e);
                float q = (r - 0.82f) / 0.09f;
                float a = r <= 1f ? Mathf.Exp(-q * q) : 0f;
                ring[x + Size * y] = new Color(1f, 1f, 1f, a);
            }
            // 속도선: 중심에서 퍼지는 가는 선. 안쪽은 투명하고 바깥으로 갈수록 진하다
            const int LineSize = 256;
            Texture2D speedTex = resources.Own(new Texture2D(LineSize, LineSize, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp });
            var speed = new Color[LineSize * LineSize];
            var rng = new System.Random(77);
            const int SpokeCount = 90;
            var spokeLevel = new float[SpokeCount];
            for (int i = 0; i < SpokeCount; i++) spokeLevel[i] = (float)rng.NextDouble();
            for (int y = 0; y < LineSize; y++)
            for (int x = 0; x < LineSize; x++)
            {
                float dx = (x + 0.5f) / LineSize * 2f - 1f, dy = (y + 0.5f) / LineSize * 2f - 1f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float ang = (Mathf.Atan2(dy, dx) / (2f * Mathf.PI) + 0.5f) * SpokeCount;
                int k = Mathf.FloorToInt(ang) % SpokeCount;
                float frac = ang - Mathf.Floor(ang);
                float line = Mathf.Clamp01(1f - Mathf.Abs(frac - 0.5f) * 2f / Mathf.Lerp(0.18f, 0.75f, spokeLevel[k]));
                float radial = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.4f, 0.95f, r)) * (r <= 1f ? 1f : 0f);
                speed[x + LineSize * y] = new Color(1f, 1f, 1f, line * radial * (0.35f + 0.65f * spokeLevel[k]));
            }
            speedTex.SetPixels(speed);
            speedTex.Apply();
            edgeTex.SetPixels(edge);
            edgeTex.Apply();
            ringTex.SetPixels(ring);
            ringTex.Apply();

            Edge = edgeTex;
            Ring = ringTex;
            Speed = speedTex;
        }
    }
}
