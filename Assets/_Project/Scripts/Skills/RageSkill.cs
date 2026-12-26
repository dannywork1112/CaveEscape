using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 분노: 연속으로 휘두르면(허공도 센다) 게이지가 차고, 가득 차면 일정 시간 강화된다. 우클릭으로 취소한다.
    /// 게이지는 다른 것을 들고 있어도 계속 줄어든다.
    /// </summary>
    public sealed class RageSkill : WeaponSkill
    {
        readonly RageData _data;
        float _lastSwing, _activeUntil;
        bool _wasActive;

        public RageSkill(SkillContext context, WeaponProfile weapon, RageData data) : base(context, weapon) => _data = data;

        public bool Active => Time.unscaledTime < _activeUntil;
        public float TimeLeft => Mathf.Max(0f, _activeUntil - Time.unscaledTime);
        /// <summary>이번 분노의 지속시간 (초).</summary>
        public float Duration { get; private set; }
        /// <summary>쌓인 연속 공격 수.</summary>
        public float Combo { get; private set; }
        public int Need => Context.Upgrades.ComboNeed(_data, Weapon);

        public override bool IsUnlocked => Bonus.Rage;
        public override bool IsBusy => Active;
        public override bool Boosted => Active;
        public override bool AutoAttack => Active && _data.AutoAttack;
        public override float Power => Active ? _data.PowerMul : 1f;
        public override StrikeProfile SelectStrike() => Active ? _data.Strike : null;
        public override SkillGauge CreateGauge() => new RageGauge(this);

        public override void OnSwing(in SwingInfo swing)
        {
            if (Active) return;
            Combo += 1f;
            _lastSwing = Time.unscaledTime;
            if (Combo >= Need) Start();
        }

        void Start()
        {
            Duration = _data.Duration + Bonus.RageTime;
            _activeUntil = Time.unscaledTime + Duration;
            Combo = 0f;
            _wasActive = true;
            Context.Fx.RageStart();
        }

        public override void Tick(in SkillInput input)
        {
            bool active = Active;
            if (_wasActive && !active) Context.Fx.RageEnd();
            _wasActive = active;
            if (!active || !input.Enabled || !input.SecondaryPressed) return;

            _activeUntil = Time.unscaledTime;
            _wasActive = false;
            Context.Fx.SkillCancel();
        }

        public override void Deselect() => _wasActive = false;

        /// <summary>마지막 공격에서 DecayDelay가 지난 뒤부터 게이지를 줄인다.</summary>
        public override void Background()
        {
            if (Combo <= 0f || Time.unscaledTime - _lastSwing <= _data.DecayDelay) return;
            Combo = Mathf.Max(0f, Combo - _data.DecayPerSec * Need * Time.unscaledDeltaTime);
        }

        public override void Reset()
        {
            Combo = 0f;
            _activeUntil = 0f;
            _wasActive = false;
        }

        public override string Status() =>
            Active ? string.Format(StringTable.Get(TextKey.MessageRageCancel), TimeLeft)
                : string.Format(StringTable.Get(TextKey.MessageRageFill), Mathf.FloorToInt(Combo), Need);
    }
}
