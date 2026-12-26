using UnityEngine;
using Volume = UnityEngine.Rendering.Volume;
using VolumeProfile = UnityEngine.Rendering.VolumeProfile;
using LensDistortion = UnityEngine.Rendering.Universal.LensDistortion;
using ChromaticAberration = UnityEngine.Rendering.Universal.ChromaticAberration;

namespace CaveEscape
{
    /// <summary>시야각 변화, 렌즈 왜곡, 색 번짐.</summary>
    public sealed class CameraLensFx
    {
        LensDistortion _lens;
        ChromaticAberration _chroma;
        Volume _volume;
        UnityEngine.Rendering.Universal.UniversalAdditionalCameraData _cameraData;
        bool _postDefault, _postForced;
        float _fovKick, _lensPulse, _chromaPulse;

        public CameraLensFx(Transform parent, RuntimeResources resources)
        {
            Camera cam = Camera.main;
            if (cam == null) return;

            // 후처리는 효과가 있는 동안에만 켜고, 끝나면 원래 값으로 되돌린다.
            _cameraData = UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(cam);

            // 씬에 미리 배치한 "Fx Volume"(Tools > Cave Escape > 후처리 볼륨 배치)이 있으면 그것을 쓴다.
            foreach (Volume existing in Object.FindObjectsByType<Volume>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (existing.gameObject.name != "Fx Volume" || existing.sharedProfile == null) continue;
                VolumeProfile copy = existing.profile; // 실행 중 복사본이라 에셋 값이 바뀌지 않는다
                if (copy.TryGet(out LensDistortion placedLens) && copy.TryGet(out ChromaticAberration placedChroma))
                {
                    _lens = placedLens;
                    _chroma = placedChroma;
                    _volume = existing;
                    existing.weight = 0f;
                    break;
                }
            }

            if (_volume == null)
            {
                var go = new GameObject("Fx Volume");
                go.transform.SetParent(parent, false);
                var volume = go.AddComponent<Volume>();
                volume.isGlobal = true;
                volume.priority = GameData.ScreenFx.VolumePriority;
                volume.weight = 0f;
                VolumeProfile profile = resources.Own(ScriptableObject.CreateInstance<VolumeProfile>());
                _lens = profile.Add<LensDistortion>(false);
                _chroma = profile.Add<ChromaticAberration>(false);
                volume.sharedProfile = profile;
                _volume = volume;
            }
        }

        /// <summary>순간적인 시야·왜곡·번짐. 지금 값보다 클 때만 올라간다.</summary>
        public void Pulse(float fov, float lens, float chroma)
        {
            if (fov > 0f) _fovKick = Mathf.Max(_fovKick, fov);
            if (lens > 0f) _lensPulse = Mathf.Max(_lensPulse, lens);
            if (chroma > 0f) _chromaPulse = Mathf.Max(_chromaPulse, chroma);
        }

        public void Update(float dt, FxMood mood, float scale)
        {
            ScreenFxRules r = GameData.ScreenFx;
            _fovKick *= Mathf.Exp(-dt * r.FovDecay);
            _lensPulse *= Mathf.Exp(-dt * r.LensDecay);
            _chromaPulse *= Mathf.Exp(-dt * r.ChromaDecay);

            // 효과가 있을 때만 후처리 볼륨을 켠다. 평소에는 볼륨이 꺼져 있어 화면에 아무 영향도 주지 않는다.
            float lens = Mathf.Clamp(_lensPulse * scale - r.ChargeLens * mood.Charge, -r.LensLimit, r.LensLimit);
            float chroma = Mathf.Clamp((_chromaPulse + r.ChargeMood.Chroma * mood.Charge + r.FlurryMood.Chroma * mood.Flurry) * scale, 0f, r.ChromaLimit);
            if (float.IsNaN(lens)) lens = 0f;
            if (float.IsNaN(chroma)) chroma = 0f;
            bool on = _lens != null && _chroma != null && (Mathf.Abs(lens) > 0.01f || chroma > 0.01f);
            if (_volume != null) _volume.weight = on ? 1f : 0f;
            if (_cameraData != null && on != _postForced)
            {
                _postForced = on;
                if (on) { _postDefault = _cameraData.renderPostProcessing; _cameraData.renderPostProcessing = true; }
                else _cameraData.renderPostProcessing = _postDefault;
            }
            if (on)
            {
                _lens.intensity.Override(lens);
                _chroma.intensity.Override(chroma);
            }
        }

        /// <summary>지금 시야각에 더할 값. 카메라에는 <see cref="GameCamera"/>가 적용한다.</summary>
        public float FovOffset(FxMood mood, float scale)
        {
            ScreenFxRules r = GameData.ScreenFx;
            return Mathf.Clamp((_fovKick - r.ChargeMood.Fov * mood.Charge + r.FlurryMood.Fov * mood.Flurry) * scale, r.FovOffsetRange.x, r.FovOffsetRange.y);
        }
    }
}
