using UnityEngine;

namespace CaveEscape
{
    /// <summary>기술과 타격감 수치. 무기마다 다른 수치는 특수 공격 에셋에 있다.</summary>
    public sealed class SkillTuning : ScriptableObject
    {
        [Tooltip("튕겨 나갔을 때 멈춤 시간에 곱하는 값")]
        public float BlockedStopScale;
        [Tooltip("멈춤 동안의 시간 배율")]
        public float HitStopTimeScale;
        [Tooltip("검기가 벽을 깰 때 소리와 효과를 내는 최소 간격 (초)")]
        public float SoftHitGap;
    }
}
