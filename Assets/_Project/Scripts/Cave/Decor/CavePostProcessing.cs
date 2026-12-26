using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace CaveEscape
{
    /// <summary>동굴 화면의 후처리: 빛 번짐, 비네트, 색감.</summary>
    public static class CavePostProcessing
    {
        static CaveDecorRules Rules => GameData.Decor;

        public static void Build(Transform owner, RuntimeResources resources)
        {
            Camera camera = Camera.main;
            if (camera == null) return;
            UniversalAdditionalCameraData data = camera.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;

            // 씬에 미리 배치한 볼륨(Tools > Cave Escape > 후처리 볼륨 배치)이 있으면 그것을 쓴다.
            foreach (Volume existing in Object.FindObjectsByType<Volume>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (existing.gameObject.name == "CaveVolume") return;

            var go = new GameObject("CaveVolume");
            go.transform.SetParent(owner, false);
            var volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = Rules.VolumePriority;

            VolumeProfile profile = resources.Own(ScriptableObject.CreateInstance<VolumeProfile>());

            Bloom bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(Rules.BloomThreshold);
            bloom.intensity.Override(Rules.BloomIntensity);
            bloom.scatter.Override(Rules.BloomScatter);
            bloom.tint.Override(Rules.BloomTint);

            Vignette vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(Rules.VignetteIntensity);
            vignette.smoothness.Override(Rules.VignetteSmoothness);

            ColorAdjustments color = profile.Add<ColorAdjustments>(true);
            color.postExposure.Override(Rules.Exposure);
            color.contrast.Override(Rules.Contrast);
            color.saturation.Override(Rules.Saturation);

            Tonemapping tone = profile.Add<Tonemapping>(true);
            tone.mode.Override(TonemappingMode.ACES);

            volume.sharedProfile = profile;
        }
    }
}
