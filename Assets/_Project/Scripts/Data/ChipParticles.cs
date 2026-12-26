using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>조각 파편.</summary>
    [Serializable]
    public struct ChipParticles
    {
        public ParticleLayer Layer;
        [Tooltip("파편을 밝게 하는 정도")]
        public float Tint;
        [Tooltip("표면 바깥으로 튀는 정도")]
        public float NormalWeight;
        [Tooltip("생성 위치 흩어짐")]
        public float Scatter;
        [Tooltip("속도")]
        public Vector2 Speed;
        [Tooltip("수명")]
        public Vector2 Life;
        [Tooltip("크기")]
        public Vector2 Size;
        [Tooltip("색 밝기 편차")]
        public Vector2 Shade;
        [Tooltip("회전 속도")]
        public float Spin;
    }
}
