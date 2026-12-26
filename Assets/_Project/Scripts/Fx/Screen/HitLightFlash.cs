using UnityEngine;

namespace CaveEscape
{
    /// <summary>타격 지점에 잠깐 켜지는 점광원.</summary>
    public sealed class HitLightFlash
    {
        readonly Light _light;
        float _peak;

        public HitLightFlash(Transform parent)
        {
            var go = new GameObject("Fx HitLight");
            go.transform.SetParent(parent, false);
            _light = go.AddComponent<Light>();
            _light.type = LightType.Point;
            _light.shadows = LightShadows.None;
            _light.intensity = 0f;
            _light.enabled = false;
        }

        public void Flash(Vector3 point, Vector3 normal, int tier, float weight, bool blocked, float boost)
        {
            ScreenFxRules r = GameData.ScreenFx;
            _light.transform.position = point + normal * r.HitLightOffset;
            _light.color = blocked ? r.BlockedLightColor : CaveLayout.Tier(tier).HitLightColor;
            _light.range = r.HitLightRange.x + r.HitLightRange.y * weight + r.HitLightRange.z * boost;
            _peak = r.HitLightPeak.x + r.HitLightPeak.y * weight + (blocked ? r.BlockedPeakBonus : 0f) + r.HitLightPeak.z * boost;
            _light.intensity = _peak;
            _light.enabled = true;
        }

        public void Update(float dt)
        {
            if (!_light.enabled) return;
            _light.intensity = Mathf.Max(0f, _light.intensity - _peak * dt * GameData.ScreenFx.HitLightDecay);
            if (_light.intensity < GameData.ScreenFx.HitLightOffBelow) _light.enabled = false;
        }
    }
}
