using UnityEngine;

namespace CaveEscape
{
    /// <summary>조준점.</summary>
    [System.Serializable]
    public struct CrosshairLayout
    {
        [Tooltip("화면 중앙 기준 조각")]
        public Rect[] Parts;
        [Tooltip("검은 외곽선 두께")]
        public float Outline;
    }
}
