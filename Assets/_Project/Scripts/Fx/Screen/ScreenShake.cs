using UnityEngine;

namespace CaveEscape
{
    /// <summary>카메라 흔들림과 타격 반동을 계산한다.</summary>
    public sealed class ScreenShake
    {
        float _trauma;                 // 0~1. 클수록 세게 흔들린다
        Vector2 _kick, _kickVelocity;  // 타격 반동(x: 고개 숙임, y: 기울기). 용수철처럼 돌아온다
        float _rumbleEnd, _rumbleLength = 1f;

        /// <summary>카메라에 더하는 흔들림.</summary>
        public Vector3 Offset { get; private set; }
        /// <summary>카메라 회전에 더하는 각도(도). x 고개, y 좌우, z 기울기.</summary>
        public Vector3 Rotation { get; private set; }

        public void AddTrauma(float amount, float cap) => _trauma = Mathf.Min(cap, _trauma + amount);

        /// <summary>흔들림이 floor보다 약하면 끌어올린다.</summary>
        public void HoldTrauma(float floor) => _trauma = Mathf.Max(_trauma, floor);

        public void Kick(float power) => _kickVelocity += new Vector2(GameData.ScreenFx.KickPitch * power, Random.Range(-1f, 1f) * GameData.ScreenFx.KickRoll * power);

        /// <summary>한동안 이어지는 울림(강타 뒤 동굴이 떨림).</summary>
        public void Rumble(float seconds)
        {
            _rumbleLength = seconds;
            _rumbleEnd = Time.unscaledTime + seconds;
        }

        public void Update(float dt, float scale)
        {
            ScreenFxRules r = GameData.ScreenFx;
            float now = Time.unscaledTime;
            if (float.IsNaN(_kick.x) || float.IsNaN(_kick.y) || float.IsNaN(_kickVelocity.x) || float.IsNaN(_kickVelocity.y) || float.IsNaN(_trauma))
            {
                _kick = _kickVelocity = Vector2.zero;
                _trauma = 0f;
            }

            if (_rumbleEnd > now) HoldTrauma(r.RumbleTrauma * Mathf.Clamp01((_rumbleEnd - now) / _rumbleLength));
            _trauma = Mathf.Max(0f, _trauma - dt * r.TraumaDecay);

            float s = Mathf.Pow(Mathf.Clamp01(_trauma), r.TraumaPower) * scale;
            float t = now * r.ShakeFrequency;
            Offset = new Vector3(Wave(t, 1f), Wave(t, 2f), Wave(t, 3f)) * (r.ShakeDistance * s);

            // 반동: 맞는 순간 고개가 숙였다가 용수철처럼 돌아온다
            _kickVelocity -= (_kick * r.KickSpring + _kickVelocity * r.KickDamping) * dt;
            _kick += _kickVelocity * dt;
            _kick = new Vector2(Mathf.Clamp(_kick.x, -r.KickLimit, r.KickLimit), Mathf.Clamp(_kick.y, -r.KickLimit, r.KickLimit));
            _kickVelocity = new Vector2(Mathf.Clamp(_kickVelocity.x, -r.KickSpeedLimit, r.KickSpeedLimit), Mathf.Clamp(_kickVelocity.y, -r.KickSpeedLimit, r.KickSpeedLimit));
            Rotation = new Vector3(
                Wave(t, 4f) * r.ShakeAngles.x * s + _kick.x * scale,
                Wave(t, 5f) * r.ShakeAngles.y * s,
                Wave(t, 6f) * r.ShakeAngles.z * s + _kick.y * scale);
        }

        static float Wave(float t, float seed) => Mathf.PerlinNoise(t, seed * 17.3f) * 2f - 1f;
    }
}
