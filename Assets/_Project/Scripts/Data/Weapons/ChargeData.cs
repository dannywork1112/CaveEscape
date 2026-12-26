using UnityEngine;

namespace CaveEscape
{
    /// <summary>충전: 좌클릭을 누르는 만큼 범위와 위력이 커지고, 떼면 내리친다.</summary>
    [CreateAssetMenu(menuName = "CaveEscape/Skill/Charge", fileName = "Charge")]
    public sealed class ChargeData : SkillData
    {
        [Tooltip("최대 충전 시간 (초). 업그레이드가 있으면 더 빨리 찬다")]
        [Range(1f, 10f)] public float MaxChargeTime = 5f;
        [Tooltip("이보다 짧게 누르고 떼면 충전 없이 일반 타격")]
        [Range(0f, 1.5f)] public float MinCharge = 0.25f;
        [Tooltip("강타가 되기 직전의 평타 대비 범위와 위력 배율. 충전을 시작할 때는 1이다")]
        [Range(1f, 3f)] public float NormalEndScale = 1.2f;

        [Header("단계")]
        [Tooltip("게이지에 보이는 일반 타격 이름 (StringTable 키)")]
        public string NormalNameKey;
        [Tooltip("순서대로 강타, 초강타. 해금 항목이 둘이라 2개를 둔다")]
        public ChargeStage[] Stages = new ChargeStage[2];

        /// <summary>stage 0 일반, 1 강타, 2 초강타.</summary>
        public string NameOf(int stage) => StringTable.Get(stage > 0 ? Stages[stage - 1].NameKey : NormalNameKey);

        public override WeaponSkill CreateSkill(SkillContext context, WeaponProfile weapon) => new ChargeSkill(context, weapon, this);

        public override float BaseValue(ItemKind kind, float fallback) => kind == ItemKind.ChargeTime ? MaxChargeTime : fallback;
    }
}
