using UnityEngine;

namespace CaveEscape
{
    /// <summary>파티클 시스템과 입자 텍스처를 코드로 만든다.</summary>
    public static class ParticleFactory
    {
        public static ParticleSystem Create(Transform parent, string objectName, Material material, int max, float gravity, float maxScreenSize)
        {
            var go = new GameObject(objectName);
            go.transform.SetParent(parent, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.loop = true;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = max;
            main.gravityModifier = gravity;
            main.startSpeed = 0f;

            var emission = ps.emission;
            emission.enabled = false;
            var shape = ps.shape;
            shape.enabled = false;

            var fade = ps.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, GameData.Particles.FadeStart), new GradientAlphaKey(0f, 1f) });
            fade.color = gradient;

            var r = go.GetComponent<ParticleSystemRenderer>();
            r.material = material;
            r.renderMode = ParticleSystemRenderMode.Billboard;
            r.maxParticleSize = maxScreenSize; // 화면 높이 대비 최대 크기. 카메라 바로 앞의 입자가 화면을 덮지 못하게 한다
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;

            ps.Play();
            return ps;
        }

        /// <summary>데이터의 설정대로 만들고, 늘어남과 크기 변화를 적용한다.</summary>
        public static ParticleSystem Create(Transform parent, string objectName, Material material, ParticleLayer layer)
        {
            ParticleSystem ps = Create(parent, objectName, material, layer.Max, layer.Gravity, layer.MaxScreenSize);
            if (layer.Stretch != Vector2.zero)
            {
                var renderer = ps.GetComponent<ParticleSystemRenderer>();
                renderer.renderMode = ParticleSystemRenderMode.Stretch;
                renderer.lengthScale = layer.Stretch.x;
                renderer.velocityScale = layer.Stretch.y;
            }
            if (layer.Growth != Vector2.zero)
            {
                var size = ps.sizeOverLifetime;
                size.enabled = true;
                size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, layer.Growth.x, 1f, layer.Growth.y));
            }
            return ps;
        }

        public static Texture2D SquareTexture()
        {
            var t = new Texture2D(2, 2, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            t.SetPixels(new[] { Color.white, Color.white, Color.white, Color.white });
            t.Apply();
            return t;
        }

        public static Texture2D SoftTexture()
        {
            const int Size = 32;
            var t = new Texture2D(Size, Size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[Size * Size];
            for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
            {
                float dx = (x + 0.5f) / Size * 2f - 1f, dy = (y + 0.5f) / Size * 2f - 1f;
                float a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                a *= a;
                px[x + Size * y] = new Color(1f, 1f, 1f, a);
            }
            t.SetPixels(px);
            t.Apply();
            return t;
        }
    }
}
