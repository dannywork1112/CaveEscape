using UnityEngine;

namespace CaveEscape
{
    /// <summary>연쇄 채굴: 발동 중의 타격에서 이어진 같은 벽으로 퍼진다. 지속시간, 쿨타임, 칸 수는 업그레이드 표에 있다.</summary>
    [CreateAssetMenu(menuName = "CaveEscape/Skill/Chain Mining", fileName = "Chain")]
    public sealed class ChainData : SkillData
    {
        [Tooltip("연쇄 채굴이 퍼지는 거리 (m)")]
        public float Reach = 3f;
        [Tooltip("연쇄 채굴 물결 사이 시간 (초)")]
        public float WaveGap = 0.06f;

        public override WeaponSkill CreateSkill(SkillContext context, WeaponProfile weapon) => new ChainMiningSkill(context, weapon, this);
    }
}
