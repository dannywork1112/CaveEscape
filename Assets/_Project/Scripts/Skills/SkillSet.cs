using System.Collections.Generic;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 무기마다 그 특수 기술들을 만들어 두고, 든 무기의 기술에 입력과 타격을 넘긴다.
    /// 기술의 종류는 알지 못한다.
    /// </summary>
    public sealed class SkillSet
    {
        readonly WeaponInventory _inventory;
        readonly List<WeaponSkill> _skills = new();

        public SkillSet(SkillContext context, WeaponInventory inventory)
        {
            _inventory = inventory;
            for (int i = 0; i < inventory.Count; i++)
            {
                WeaponProfile weapon = inventory.Get(i);
                if (weapon == null) continue;
                foreach (SkillData data in weapon.Specials)
                    if (data != null) _skills.Add(data.CreateSkill(context, weapon));
            }
        }

        public IReadOnlyList<WeaponSkill> All => _skills;

        /// <summary>든 무기의 해금된 특수 기술. 없으면 null.</summary>
        public WeaponSkill Selected
        {
            get
            {
                WeaponProfile weapon = _inventory.Current;
                foreach (WeaponSkill skill in _skills)
                    if (skill.Weapon == weapon) return skill.IsUnlocked ? skill : null;
                return null;
            }
        }

        /// <summary>청소기를 들면 쓰는 기술이 없다.</summary>
        WeaponSkill InHand => _inventory.VacuumEquipped ? null : Selected;

        public bool Busy
        {
            get
            {
                foreach (WeaponSkill skill in _skills)
                    if (skill.IsBusy) return true;
                return false;
            }
        }

        public bool Boosted => Selected?.Boosted ?? false;
        public bool AutoAttack => Selected?.AutoAttack ?? false;
        public StrikeProfile SelectStrike() => Selected?.SelectStrike();
        public float Scale => Selected?.Scale ?? 1f;
        public float Power => Selected?.Power ?? 1f;
        public float MoveMultiplier => Selected?.MoveMultiplier ?? 1f;

        public void ModifyStrike(ref StrikeValues values) => Selected?.ModifyStrike(ref values);

        /// <summary>든 무기의 index번째 특수 기술(<see cref="WeaponProfile.Specials"/> 순서)을 쓴다. 해금 전이면 아무것도 하지 않는다.</summary>
        public void Use(int index)
        {
            WeaponProfile weapon = _inventory.Current;
            foreach (WeaponSkill skill in _skills)
                if (skill.Weapon == weapon && index-- == 0)
                {
                    if (skill.IsUnlocked) skill.OnSecondary();
                    return;
                }
        }

        public void Update(in SkillInput input)
        {
            foreach (WeaponSkill skill in _skills) skill.Background();

            WeaponSkill inHand = InHand;
            foreach (WeaponSkill skill in _skills)
                if (skill != inHand) skill.Deselect();
            inHand?.Tick(input);
        }

        public void Advance()
        {
            foreach (WeaponSkill skill in _skills) skill.Advance();
        }

        public void OnSwing(in SwingInfo swing) => InHand?.OnSwing(swing);

        public bool AfterStrike(Ray ray, float strength, bool canFire)
        {
            bool swing = false;
            foreach (WeaponSkill skill in _skills) swing |= skill.AfterStrike(ray, strength, canFire, skill.Weapon == _inventory.Current);
            return swing;
        }

        public void ConsumeShots()
        {
            foreach (WeaponSkill skill in _skills) skill.ConsumeShot();
        }

        public void ClearEffects()
        {
            foreach (WeaponSkill skill in _skills) skill.ClearEffects();
        }

        public void Reset()
        {
            foreach (WeaponSkill skill in _skills) skill.Reset();
        }

        public string Status() => Selected?.Status() ?? "";
    }
}
