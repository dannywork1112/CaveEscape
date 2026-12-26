using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>먼지.</summary>
    [Serializable]
    public struct DustParticles
    {
        public ParticleLayer Layer;
        [Tooltip("먼지 기본색")]
        public Color Color;
        [Tooltip("벽 색에 섞는 비율")]
        public float Blend;
        [Tooltip("먼지 진하기")]
        public float Alpha;
        [Tooltip("생성 위치 흩어짐")]
        public float Scatter;
        [Tooltip("방향 흩어짐")]
        public float Spread;
        [Tooltip("속도")]
        public Vector2 Speed;
        [Tooltip("크기")]
        public Vector2 Size;
        [Tooltip("수명")]
        public Vector2 Life;
    }
}
