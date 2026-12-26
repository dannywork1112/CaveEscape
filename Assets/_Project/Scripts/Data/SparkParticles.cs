using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>불꽃.</summary>
    [Serializable]
    public struct SparkParticles
    {
        public ParticleLayer Layer;
        [Tooltip("표면 바깥으로 튀는 정도")]
        public float NormalWeight;
        [Tooltip("속도 배수")]
        public Vector2 Speed;
        [Tooltip("수명")]
        public Vector2 Life;
        [Tooltip("크기")]
        public Vector2 Size;
        [Tooltip("불꽃색 (어두운 쪽)")]
        public Color ColorFrom;
        [Tooltip("불꽃색 (밝은 쪽)")]
        public Color ColorTo;
    }
}
