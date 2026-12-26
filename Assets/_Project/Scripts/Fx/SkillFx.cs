using UnityEngine;

namespace CaveEscape
{
    /// <summary>특수 기술(분노, 충전, 연쇄 채굴, 검기)의 연출.</summary>
    public sealed class SkillFx
    {
        readonly FxContext _fx;
        readonly ImpactFx _impact;

        public SkillFx(FxContext fx, ImpactFx impact)
        {
            _fx = fx;
            _impact = impact;
        }

        static SkillFxRules Rules => GameData.SkillFx;

        public void ChargeStop()
        {
            _fx.Mood.ChargeTarget = 0f;
            _fx.Mood.Super = false;
        }

        public void ChainStart()
        {
            ChainBuffLook look = GameData.ChainLook;
            _fx.PlayUi(_fx.Sounds.Power, Rules.ChainStartSound.Volume, Rules.ChainStartSound.Pitch);
            _fx.Overlay.Ring(_fx.Ahead(Rules.RingDistance), look.Color);
            _fx.Overlay.Flash(look.Color, look.StartFlash);
            _fx.Shake.AddTrauma(look.StartShake, look.StartShake);
        }

        public void ChainEnd()
        {
            ChainBuffLook look = GameData.ChainLook;
            _fx.PlayUi(_fx.Sounds.SwingHeavy, Rules.ChainEndSound.Volume, Rules.ChainEndSound.Pitch);
            _fx.Overlay.Flash(look.Color, look.EndFlash);
        }

        public void Active(bool on) => _fx.Mood.FlurryTarget = on ? 1f : 0f;

        /// <summary>가장 큰 타격이 나가는 순간.</summary>
        void Burst()
        {
            _fx.PlayUi(_fx.Sounds.Burst, Rules.BurstSound.Volume, Rules.BurstSound.Pitch);
            _fx.PlayUi(_fx.Sounds.Boom, Rules.BoomSound.Volume, Rules.BoomSound.Pitch);
            _fx.PlayUi(_fx.Sounds.Rumble, Rules.BurstRumbleSound.Volume, Rules.BurstRumbleSound.Pitch);
            _fx.Overlay.Ring(_fx.Ahead(Rules.BurstRingDistance), Rules.BurstRingColor);
            _fx.Apply(FxPresets.BigBurst);
            _impact.ArmBigHit();
        }

        public void ComboStep(int step)
        {
            _fx.PlayUi(_fx.Sounds.Riser, Rules.ComboSound.Volume + Rules.ComboSoundStep.Volume * step, Rules.ComboSound.Pitch + Rules.ComboSoundStep.Pitch * step);
            _fx.Overlay.Flash(Rules.ComboFlashColor, Rules.ComboFlash.x + Rules.ComboFlash.y * step);
            _fx.Shake.AddTrauma(Rules.ComboTrauma * step, Rules.ComboTraumaCap);
        }

        public void RageStart()
        {
            _fx.PlayUi(_fx.Sounds.Power, Rules.RagePowerSound.Volume, Rules.RagePowerSound.Pitch);
            _fx.PlayUi(_fx.Sounds.Rumble, Rules.RageRumbleSound.Volume, Rules.RageRumbleSound.Pitch);
            _fx.Overlay.Ring(_fx.Ahead(Rules.RingDistance), Rules.RageRingColor);
            _fx.Apply(FxPresets.RageStart);
        }

        public void RageEnd() => PlayEnd(Rules.RageEndSound, FxPresets.RageEnd);

        public void Cancel() => PlayEnd(Rules.RageCancelSound, FxPresets.RageCancel);

        void PlayEnd(SoundMix sound, ScreenImpulse impulse)
        {
            _fx.PlayUi(_fx.Sounds.SwingHeavy, sound.Volume, sound.Pitch);
            _fx.Apply(impulse);
        }

        public void ChargeLevel(float t01, int stage)
        {
            _fx.Mood.ChargeTarget = Mathf.Clamp01(t01);
            _fx.Mood.Super = stage >= 2;
            float from = Rules.ChargeShakeFrom;
            if (t01 > from) _fx.Shake.HoldTrauma(Rules.ChargeShake.x + Rules.ChargeShake.y * Mathf.Clamp01((t01 - from) / (1f - from)));
        }

        public void ChargeStage(int stage)
        {
            if (stage == 1)
            {
                _fx.PlayUi(_fx.Sounds.Clang, Rules.ChargeStrongSound.Volume, Rules.ChargeStrongSound.Pitch);
                _fx.Apply(FxPresets.ChargeStrong);
                return;
            }

            _fx.PlayUi(_fx.Sounds.Rumble, Rules.ChargeRumbleSound.Volume, Rules.ChargeRumbleSound.Pitch);
            _fx.PlayUi(_fx.Sounds.Riser, Rules.ChargeRiserSound.Volume, Rules.ChargeRiserSound.Pitch);
            _fx.Apply(FxPresets.ChargeSuper);
        }

        public void ChargeRelease(int stage)
        {
            _fx.Mood.ChargeTarget = 0f;
            _fx.Mood.Super = false;
            if (stage <= 0) return;
            if (stage >= 2) { Burst(); return; }

            _fx.PlayUi(_fx.Sounds.Burst, Rules.ChargeReleaseSound.Volume, Rules.ChargeReleaseSound.Pitch);
            _fx.Apply(FxPresets.ReleaseStrong);
            _impact.ArmBigHit();
        }
    }
}
