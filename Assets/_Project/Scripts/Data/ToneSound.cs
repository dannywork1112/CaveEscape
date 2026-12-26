using UnityEngine;

namespace CaveEscape
{
    /// <summary>음계 알림음 합성 값.</summary>
    [System.Serializable]
    public sealed class ToneSound
    {
        [Tooltip("길이(초)")]
        public float Seconds;
        [Tooltip("음과 시작 시각")]
        public ToneNote[] Notes;
        [Tooltip("잦아드는 빠르기")]
        public float Decay;
        [Tooltip("크기")]
        public float Level;
    }
}
