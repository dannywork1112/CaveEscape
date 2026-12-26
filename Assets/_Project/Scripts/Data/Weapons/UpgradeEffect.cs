using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>강화 한 단계가 올려 주는 효과.</summary>
    [Serializable]
    public class UpgradeEffect
    {
        public UpgradeTarget Target;
        [Tooltip("최고 레벨일 때의 배율. 레벨 0은 항상 1배")]
        public float AtMax = 1.5f;
        [Tooltip("레벨 진행(가로 0~1)에 따라 배율이 늘어나는 비율(세로 0~1). 기본은 직선")]
        public AnimationCurve Curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

        public UpgradeEffect() { }
        public UpgradeEffect(UpgradeTarget target, float atMax) { Target = target; AtMax = atMax; }
    }
}
