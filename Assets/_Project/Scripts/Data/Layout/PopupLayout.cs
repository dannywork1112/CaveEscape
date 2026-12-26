using UnityEngine;

namespace CaveEscape
{
    /// <summary>판매 금액 표시의 움직임.</summary>
    [System.Serializable]
    public struct PopupLayout
    {
        [Tooltip("투입구 화면 위치 기준")]
        public Rect Area;
        [Tooltip("투입구 위로 띄우는 높이(m)")]
        public float WorldLift;
        [Tooltip("커지는 빠르기")]
        public float GrowSpeed;
        [Tooltip("올라가는 단계 수")]
        public float RiseSteps;
        [Tooltip("한 단계 높이")]
        public float RiseStep;
        [Tooltip("사라지기 시작하는 시점 (0~1)")]
        public float FadeFrom;
    }
}
