using UnityEngine;

namespace CaveEscape
{
    /// <summary>눈을 따라다니며 공중에 떠다니는 먼지.</summary>
    public static class DustMotes
    {
        static CaveDecorRules Rules => GameData.Decor;

        public static void Create(Transform eye, RuntimeResources resources)
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            Material material = resources.Own(new Material(shader) { mainTexture = resources.Own(SoftTexture()) });

            var go = new GameObject("DustMotes");
            go.transform.SetParent(eye, false);
            go.transform.localPosition = Vector3.zero;
            ParticleSystem motes = go.AddComponent<ParticleSystem>();
            motes.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = motes.main;
            main.loop = true;
            main.prewarm = true;
            main.playOnAwake = true;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = Rules.MoteMax;
            main.startLifetime = new ParticleSystem.MinMaxCurve(Rules.MoteLifetime.x, Rules.MoteLifetime.y);
            main.startSpeed = new ParticleSystem.MinMaxCurve(Rules.MoteSpeed.x, Rules.MoteSpeed.y);
            main.startSize = new ParticleSystem.MinMaxCurve(Rules.MoteSize.x, Rules.MoteSize.y);
            main.startColor = new ParticleSystem.MinMaxGradient(Rules.MoteWarm, Rules.MoteCool);

            var emission = motes.emission;
            emission.rateOverTime = Rules.MoteRate;

            var shape = motes.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = Rules.MoteArea;

            var noise = motes.noise;
            noise.enabled = true;
            noise.strength = Rules.MoteNoiseStrength;
            noise.frequency = Rules.MoteNoiseFrequency;

            var fade = motes.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, Rules.MoteFadeTimes.x), new GradientAlphaKey(1f, Rules.MoteFadeTimes.y), new GradientAlphaKey(0f, 1f) });
            fade.color = gradient;

            var r = go.GetComponent<ParticleSystemRenderer>();
            r.material = material;
            r.renderMode = ParticleSystemRenderMode.Billboard;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;

            motes.Play();
        }

        static Texture2D SoftTexture()
        {
            const int Size = 32;
            var t = new Texture2D(Size, Size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[Size * Size];
            for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
            {
                float dx = (x + 0.5f) / Size * 2f - 1f, dy = (y + 0.5f) / Size * 2f - 1f;
                float a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                px[x + Size * y] = new Color(1f, 1f, 1f, a * a);
            }

            t.SetPixels(px);
            t.Apply();
            return t;
        }
    }
}
