using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 특수 기술 하나의 동작. 어떤 공격 프로필을 쓸지, 값을 어떻게 바꿀지, 게이지를 어떻게 그릴지를 기술이 스스로 정한다.
    /// 값은 <see cref="SkillData"/>를 상속한 에셋에서 읽는다. 필요한 것만 재정의한다.
    /// </summary>
    public abstract class WeaponSkill
    {
        protected readonly SkillContext Context;

        protected WeaponSkill(SkillContext context, WeaponProfile weapon)
        {
            Context = context;
            Weapon = weapon;
        }

        /// <summary>이 기술을 가진 무기.</summary>
        public WeaponProfile Weapon { get; }
        public WeaponBonus Bonus => Context.Upgrades.Bonus(Weapon);

        // 상태
        /// <summary>업그레이드로 해금됐는가.</summary>
        public virtual bool IsUnlocked => true;
        /// <summary>쓰는 중이라 무기를 바꿀 수 없다.</summary>
        public virtual bool IsBusy => false;
        /// <summary>강화 상태가 켜져 있다. 멈춤 시간과 화면 분위기가 달라진다.</summary>
        public virtual bool Boosted => false;

        // 입력
        /// <summary>좌클릭을 기술이 직접 쓰는가. 켜면 PrimaryReady일 때만 타격이 나간다.</summary>
        public virtual bool TakesPrimary => false;
        /// <summary>TakesPrimary인 기술이 지금 타격을 내보내는가.</summary>
        public virtual bool PrimaryReady => false;
        /// <summary>좌클릭 없이도 자동으로 때린다.</summary>
        public virtual bool AutoAttack => false;

        // 타격에 주는 영향
        /// <summary>평타 대신 쓸 공격. null이면 평타.</summary>
        public virtual StrikeProfile SelectStrike() => null;
        /// <summary>범위와 밀기에 곱하는 배율.</summary>
        public virtual float Scale => 1f;
        /// <summary>벽에 입히는 피해와 타격 강도에 곱하는 위력.</summary>
        public virtual float Power => 1f;
        /// <summary>배율로 표현할 수 없는 타격 값(멈춤 시간 등)을 바꾼다.</summary>
        public virtual void ModifyStrike(ref StrikeValues values) { }
        public virtual float MoveMultiplier => 1f;

        // 보이는 모습
        /// <summary>도구가 빛나는 남은 시간. 빛나지 않으면 null.</summary>
        public virtual float? GlowTime => null;
        /// <summary>도구를 치켜드는 정도 0~1. 치켜들지 않으면 null.</summary>
        public virtual float? HoldProgress => null;
        /// <summary>이 기술의 화면 게이지. 없으면 null.</summary>
        public virtual SkillGauge CreateGauge() => null;
        /// <summary>HUD에 보일 안내 문구.</summary>
        public abstract string Status();

        // 진행
        /// <summary>우클릭.</summary>
        public virtual void OnSecondary() { }
        /// <summary>든 동안 매 프레임.</summary>
        public virtual void Tick(in SkillInput input) { }
        /// <summary>다른 무기나 청소기를 든 동안.</summary>
        public virtual void Deselect() { }
        /// <summary>들고 있지 않아도 매 프레임, 입력 처리보다 먼저.</summary>
        public virtual void Background() { }
        /// <summary>들고 있지 않아도 매 프레임, 멈춤 처리 뒤.</summary>
        public virtual void Advance() { }
        /// <summary>평타를 한 번 휘둘렀다.</summary>
        public virtual void OnSwing(in SwingInfo swing) { }
        /// <summary>타격 처리 뒤 매 프레임. held는 이 기술의 무기를 들고 있는지. 따로 휘두르기 연출이 필요하면 true.</summary>
        public virtual bool AfterStrike(Ray ray, float strength, bool canFire, bool held) => false;
        /// <summary>내보낸 타격이 처리됐다.</summary>
        public virtual void ConsumeShot() { }
        /// <summary>날아가거나 예약된 것을 지운다.</summary>
        public virtual void ClearEffects() { }
        /// <summary>새 판: 게이지와 지속 효과를 비운다.</summary>
        public virtual void Reset() => ClearEffects();
    }
}
