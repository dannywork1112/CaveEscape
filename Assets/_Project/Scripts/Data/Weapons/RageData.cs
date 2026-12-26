using UnityEngine;

namespace CaveEscape
{
    /// <summary>분노: 연속으로 휘둘러 게이지를 채우면 일정 시간 강화된 공격을 한다.</summary>
    [CreateAssetMenu(menuName = "CaveEscape/Skill/Rage", fileName = "Rage")]
    public sealed class RageData : SkillData
    {
        [Tooltip("분노 지속시간 (초, 강화 전)")]
        [Range(0.5f, 20f)] public float Duration = 5f;
        [Tooltip("분노 중에 평타 대신 쓰는 공격. 비워 두면 평타를 쓴다")]
        public StrikeProfile Strike;
        [Tooltip("켜면 분노 중에는 좌클릭을 누르지 않아도 자동으로 때린다")]
        public bool AutoAttack = true;
        [Tooltip("분노에 들어가는 데 필요한 연속 공격 횟수. 허공에 휘둘러도 찬다")]
        [Range(5, 100)] public int ComboNeed = 30;
        [Tooltip("마지막 공격 뒤 게이지가 줄기 시작할 때까지의 시간 (초)")]
        [Range(0f, 5f)] public float DecayDelay = 1f;
        [Tooltip("게이지가 줄어드는 속도 (가득 찬 게이지 대비 1초당 비율)")]
        [Range(0.05f, 2f)] public float DecayPerSec = 0.25f;
        [Tooltip("분노 중 위력 배율. 단단한 벽에 입히는 피해와 타격 강도에 곱한다")]
        [Range(0.1f, 3f)] public float PowerMul = 0.8f;


        public override WeaponSkill CreateSkill(SkillContext context, WeaponProfile weapon) => new RageSkill(context, weapon, this);

        public override float BaseValue(ItemKind kind, float fallback) =>
            kind == ItemKind.RageNeed ? ComboNeed : kind == ItemKind.RageTime ? Duration : fallback;
    }
}
