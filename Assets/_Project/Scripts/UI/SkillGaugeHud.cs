using System.Collections.Generic;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>지금 든 무기의 특수 기술 게이지를 그린다.</summary>
    public sealed class SkillGaugeHud
    {
        readonly SkillSet _skills;
        readonly WeaponInventory _inventory;
        readonly Dictionary<WeaponSkill, SkillGauge> _gauges = new();

        public SkillGaugeHud(SkillSet skills, WeaponInventory inventory)
        {
            _skills = skills;
            _inventory = inventory;
            foreach (WeaponSkill skill in skills.All)
            {
                SkillGauge gauge = skill.CreateGauge();
                if (gauge != null) _gauges.Add(skill, gauge);
            }
        }

        public void Draw(bool menuOpen)
        {
            if (menuOpen || _inventory.VacuumEquipped) return;

            WeaponSkill skill = _skills.Selected;
            if (skill != null && _gauges.TryGetValue(skill, out SkillGauge gauge))
                gauge.Draw(new Vector2(PixelUi.ScreenWidth * 0.5f, PixelUi.ScreenHeight * 0.5f));
        }
    }
}
