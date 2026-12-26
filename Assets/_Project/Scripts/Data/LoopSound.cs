using UnityEngine;

namespace CaveEscape
{
    /// <summary>반복 소리(청소기) 합성 값.</summary>
    [System.Serializable]
    public sealed class LoopSound
    {
        [Tooltip("웅웅거리는 주파수")]
        public HumTone[] Hum;
        [Tooltip("바람 잡음 저역 통과")]
        public float NoiseCutoff;
        [Tooltip("바람 잡음 크기")]
        public float NoiseLevel;
        [Tooltip("출렁임 빠르기")]
        public float PulseRate;
        [Tooltip("출렁임 깊이")]
        public float PulseDepth;
    }
}
