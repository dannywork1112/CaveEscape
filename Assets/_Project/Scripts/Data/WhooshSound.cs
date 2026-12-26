using UnityEngine;

namespace CaveEscape
{
    /// <summary>휘두르는 소리 합성 값.</summary>
    [System.Serializable]
    public sealed class WhooshSound
    {
        [Tooltip("길이(초)")]
        public float Seconds;
        [Tooltip("낮은 경계 주파수")]
        public float Low;
        [Tooltip("높은 경계 주파수")]
        public float High;
        [Tooltip("크기")]
        public float Level;
    }
}
