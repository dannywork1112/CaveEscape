using UnityEngine;

namespace CaveEscape
{
    /// <summary>블록 타격의 소리, 파편, 화면 반응.</summary>
    public sealed class ImpactFx
    {
        readonly FxContext _fx;
        float _lastHitTime, _bigUntil;

        public ImpactFx(FxContext fx) => _fx = fx;

        /// <summary>잠시 안에 처리되는 다음 타격을 큰 타격으로 연출한다.</summary>
        public void ArmBigHit() => _bigUntil = Time.unscaledTime + GameData.Impact.BigHitWindow;

        /// <summary>count는 부서진 블록 수, tier는 벽 종류(1~4), blocked는 너무 단단해 하나도 안 깨졌을 때.</summary>
        public void Hit(Vector3 point, Vector3 normal, int count, int tier, bool blocked, Color wall)
        {
            ImpactFxRules r = GameData.Impact;
            tier = Mathf.Clamp(tier, 1, GameData.CaveTerrain.Tiers.Length);
            Vector3 n = normal.sqrMagnitude > 0.01f ? normal.normalized : Vector3.up;
            float now = Time.unscaledTime;
            // 난타처럼 연달아 맞을 때는 효과를 줄여 화면이 계속 뒤집히지 않게 한다.
            float gate = Mathf.Clamp((now - _lastHitTime) / r.ChainHitTime, r.ChainHitMin, 1f);
            _lastHitTime = now;
            bool big = now < _bigUntil && !blocked;
            if (big) _bigUntil = 0f;

            if (blocked)
            {
                _fx.Audio.Play(_fx.Sounds.Clang, point, r.BlockedVolume, Random.Range(r.HitPitch.x, r.HitPitch.y), r.HitSpatial);
                _fx.Particles.Spark(point, n, r.BlockedSparks, r.BlockedSparkSpeed);
                _fx.Shake.AddTrauma(r.BlockedTrauma * gate, r.BlockedTraumaCap);
                _fx.Shake.Kick(r.BlockedKick * gate);
                return;
            }

            float weight = Mathf.Clamp01(count / r.FullWeightCount);
            _fx.Audio.Play(_fx.Sounds.Hit(tier), point, r.HitVolume.x + r.HitVolume.y * weight, Random.Range(r.HitPitch.x, r.HitPitch.y) - r.HeavyPitchDrop * weight, r.HitSpatial);
            if (count >= r.BoomFrom) _fx.Audio.Play(_fx.Sounds.Boom, point, r.BoomVolume.x + r.BoomVolume.y * weight, Random.Range(r.BoomPitch.x, r.BoomPitch.y) - r.BoomPitchDrop * weight, r.BoomSpatial);

            _fx.Particles.Chips(point, n, Mathf.Clamp((int)(count * r.ChipsPerCount * Mathf.Lerp(r.ChipsChainRatio, 1f, gate)) * (big ? r.ChipsBigMultiplier : 1), r.ChipsMin, r.ChipsMax), wall);
            _fx.Particles.Dust(point, n, Mathf.Clamp(Mathf.RoundToInt((r.DustBase + count / r.CountPerDust) * gate), 1, big ? r.DustBigMax : r.DustMax), wall);
            if (tier >= r.SparkFromTier) _fx.Particles.Spark(point, n, CaveLayout.Tier(tier).Sparks + (big ? r.BigSparks : 0), r.SparkSpeed);

            // 평타는 아주 살짝만 흔들린다. 시야 변화와 왜곡은 강타 명중 때만 쓴다.
            float power = (r.KickPower.x + r.KickPower.y * weight) * gate;
            _fx.Shake.AddTrauma(Mathf.Clamp(r.TraumaBase + count * r.TraumaPerCount + (tier - 1) * r.TraumaPerTier, r.TraumaRange.x, r.TraumaRange.y) * gate, r.TraumaCap);
            _fx.Shake.Kick(power);
            if (big) _fx.HitLight.Flash(point, n, tier, weight, false, 1f); // 번쩍임은 강타 명중 때만

            // 큰 타격은 주변 암벽에서 돌가루와 자갈이 쏟아진다
            if (count >= r.RubbleFrom) _fx.Rubble.Start(point, n, wall, Mathf.Clamp(count * r.RubblePerCount, r.RubbleRate.x, r.RubbleRate.y), Mathf.Lerp(r.RubbleTime.x, r.RubbleTime.y, weight));

            if (big)
            {
                _fx.Shake.AddTrauma(r.BigTrauma, 1f);
                _fx.Shake.Kick(r.BigKick);
                _fx.Rubble.Start(point, n, wall, r.BigRubbleRate, r.BigRubbleTime);
                _fx.Overlay.Ring(point, r.BigRingColor);
            }
        }
    }
}
