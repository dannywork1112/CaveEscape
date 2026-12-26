using UnityEngine;

namespace CaveEscape
{
    /// <summary>특수 기술 하나의 화면 게이지. 기술이 <see cref="WeaponSkill.CreateGauge"/>에서 자기 게이지를 만든다.</summary>
    public abstract class SkillGauge
    {
        /// <summary>게이지를 그린다. center는 조준점이다.</summary>
        public abstract void Draw(Vector2 center);

        protected static SkillHudRules Rules => GameData.SkillHud;
    }
}
