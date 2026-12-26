using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 특수 기술의 데이터. 종류마다 이 클래스를 상속해서 필요한 값만 가지고, 그 값으로 움직이는 동작을 만든다.
    /// 새 기술은 데이터 클래스와 <see cref="WeaponSkill"/> 클래스를 하나씩 추가하면 된다.
    /// </summary>
    public abstract class SkillData : ScriptableObject
    {
        /// <summary>이 데이터를 쓰는 동작을 weapon 몫으로 하나 만든다.</summary>
        public abstract WeaponSkill CreateSkill(SkillContext context, WeaponProfile weapon);

        /// <summary>강화 화면에 보일 기본 수치. 이 기술과 상관없는 항목이면 fallback.</summary>
        public virtual float BaseValue(ItemKind kind, float fallback) => fallback;
    }
}
