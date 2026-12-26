using UnityEngine;

namespace CaveEscape
{
    /// <summary>해머 충전: 좌클릭을 누르는 만큼 범위와 위력이 커지고, 떼면 내리친다. 우클릭으로 취소한다.</summary>
    public sealed class ChargeSkill : WeaponSkill
    {
        /// <summary>잠긴 단계에 닿지 않도록 남기는 시간 (초).</summary>
        const float LockedStageMargin = 0.001f;

        readonly ChargeData _data;
        float _startTime;

        public ChargeSkill(SkillContext context, WeaponProfile weapon, ChargeData data) : base(context, weapon) => _data = data;

        public bool IsCharging { get; private set; }
        public override bool IsBusy => IsCharging;
        public override bool TakesPrimary => true;
        public override bool PrimaryReady => Firing;
        public override float Power => Firing ? FireScale : 1f;
        public override float Scale => Firing ? FireScale : IsCharging ? PreviewScale : 1f;
        public override float MoveMultiplier => IsCharging ? Bonus.ChargeMove : 1f;
        public override float? HoldProgress => IsCharging ? Mathf.Clamp01(ChargeTime / _data.MaxChargeTime) : null;
        public override SkillGauge CreateGauge() => new ChargeGauge(this);
        /// <summary>모으는 중이거나 내보내는 단계. 0 일반, 1 강타, 2 초강타.</summary>
        int EffectiveStage => Firing ? FiredStage : IsCharging ? Stage : 0;
        /// <summary>충전한 시간 (초).</summary>
        public float ChargeTime { get; private set; }
        /// <summary>0 일반, 1 강타, 2 초강타.</summary>
        public int Stage { get; private set; }
        /// <summary>떼어서 타격을 내보낼 차례다.</summary>
        public bool Firing { get; private set; }
        /// <summary>내보내는 타격의 단계.</summary>
        public int FiredStage { get; private set; }
        public float FireScale { get; private set; } = 1f;
        /// <summary>지금 떼면 적용될 배율. 충전 중 타격 외곽선에 쓴다.</summary>
        public float PreviewScale { get; private set; } = 1f;

        /// <summary>해금한 단계의 끝까지만 충전된다. 다음 단계가 되기 직전에서 멈춘다.</summary>
        public float Limit => Bonus.Super ? _data.MaxChargeTime
            : _data.Stages[Bonus.Strong ? 1 : 0].Time - LockedStageMargin;
        public float StrongTime => _data.Stages[0].Time;
        public string StageName(int stage) => _data.NameOf(stage);
        public float SuperTime => _data.Stages[1].Time;
        /// <summary>지금 충전 시간의 배율.</summary>
        public float CurrentScale => ScaleFor(ChargeTime);

        /// <summary>충전 시간 time이 닿는 단계. 0 일반, 1 강타, 2 초강타.</summary>
        int StageAt(float time)
        {
            int stage = 0;
            while (stage < _data.Stages.Length && time >= _data.Stages[stage].Time) stage++;
            return stage;
        }

        /// <summary>단계 공격의 멈춤 시간을 넣는다. 칸 수와 층 수는 <see cref="Scale"/>을 따라 평타에서 정해진다.</summary>
        public override void ModifyStrike(ref StrikeValues values)
        {
            if (EffectiveStage > 0) values.HitStop = _data.Stages[EffectiveStage - 1].HitStop;
        }

        public override void ConsumeShot() => Firing = false;

        public override void Tick(in SkillInput input)
        {
            float now = Time.unscaledTime;
            if (!IsCharging)
            {
                if (input.Enabled && !input.HitPending && input.AttackReady && input.PrimaryPressed)
                {
                    IsCharging = true;
                    _startTime = now;
                    ChargeTime = 0f;
                    Stage = 0;
                    PreviewScale = 1f;
                }
                return;
            }

            if (!input.Enabled || input.SecondaryPressed)
            {
                Cancel();
                return;
            }

            // 업그레이드만큼 빨리 찬다
            float speed = _data.MaxChargeTime / Mathf.Max(1f, _data.MaxChargeTime - Bonus.ChargeLess);
            ChargeTime = Mathf.Min(Limit, (now - _startTime) * speed);
            int stage = StageAt(ChargeTime);
            if (stage > Stage)
            {
                Stage = stage;
                Context.Fx.ChargeStage(stage);
            }

            PreviewScale = ScaleFor(ChargeTime);
            Context.Fx.ChargeLevel(ChargeTime / _data.MaxChargeTime, stage);
            if (input.PrimaryHeld) return; // 최대 충전이어도 떼거나 취소할 때까지 들고 있는다

            bool charged = ChargeTime >= _data.MinCharge;
            FireScale = PreviewScale;
            int fired = charged ? stage : 0;
            FiredStage = fired;
            Firing = true;
            IsCharging = false;
            Context.Fx.ChargeRelease(fired);
        }

        /// <summary>충전 시간에 따른 평타 대비 배율. 단계 안에서는 이어서 커지고, 단계가 바뀔 때 뛴다. 최소 충전 전에는 1이다.</summary>
        float ScaleFor(float time)
        {
            if (time < _data.MinCharge) return 1f;

            int stage = StageAt(time);
            float from = stage == 0 ? 0f : _data.Stages[stage - 1].Time;
            float to = stage < _data.Stages.Length ? _data.Stages[stage].Time : _data.MaxChargeTime;
            float startScale = stage == 0 ? 1f : _data.Stages[stage - 1].StartScale;
            float endScale = stage == 0 ? _data.NormalEndScale : _data.Stages[stage - 1].EndScale;
            return Mathf.Lerp(startScale, endScale, Mathf.InverseLerp(from, to, time));
        }

        public override void Deselect() => Cancel();

        public void Cancel()
        {
            if (!IsCharging) return;
            IsCharging = false;
            Context.Fx.ChargeStop();
            Context.Fx.SkillCancel();
        }

        public override void Reset()
        {
            IsCharging = false;
            Firing = false;
        }

        public override string Status() =>
            IsCharging ? StringTable.Get(TextKey.MessageChargeRelease) : StringTable.Get(TextKey.MessageChargeStart);
    }
}
