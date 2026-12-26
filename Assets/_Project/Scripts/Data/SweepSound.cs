using UnityEngine;

namespace CaveEscape
{
    /// <summary>올라가는 소리 합성 값.</summary>
    [System.Serializable]
    public sealed class SweepSound
    {
        [Tooltip("길이(초)")]
        public float Seconds;
        [Tooltip("시작 주파수")]
        public float StartFrequency;
        [Tooltip("끝 주파수")]
        public float EndFrequency;
        [Tooltip("크기")]
        public float Level;
    }
}
