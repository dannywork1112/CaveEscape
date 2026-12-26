using UnityEngine;

namespace CaveEscape
{
    /// <summary>타격음 합성 값.</summary>
    [System.Serializable]
    public sealed class ImpactSound
    {
        [Tooltip("길이(초)")]
        public float Seconds;
        [Tooltip("시작 주파수")]
        public float StartFrequency;
        [Tooltip("끝 주파수")]
        public float EndFrequency;
        [Tooltip("저음이 잦아드는 빠르기")]
        public float SineDecay;
        [Tooltip("잡음 저역 통과 (0이면 거르지 않음)")]
        public float NoiseCutoff;
        [Tooltip("잡음이 잦아드는 빠르기")]
        public float NoiseDecay;
        [Tooltip("갈라지는 소리 세기")]
        public float Crack;
        [Tooltip("금속 배음 주파수")]
        public float[] Partials;
        [Tooltip("배음이 잦아드는 빠르기")]
        public float PartialDecay;
    }
}
