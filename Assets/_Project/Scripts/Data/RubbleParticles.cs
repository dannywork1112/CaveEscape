using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>무너질 때 떨어지는 자갈과 먼지.</summary>
    [Serializable]
    public struct RubbleParticles
    {
        [Tooltip("표면에서 떨어진 거리")]
        public Vector2 Normal;
        [Tooltip("위쪽 높이")]
        public Vector2 Height;
        [Tooltip("흩어짐")]
        public float Scatter;
        [Tooltip("자갈이 나올 확률 (나머지는 먼지)")]
        public float ChipChance;
        [Tooltip("옆으로 흐르는 속도")]
        public float Drift;
        [Tooltip("자갈 낙하 속도")]
        public Vector2 Fall;
        [Tooltip("자갈 수명")]
        public Vector2 ChipLife;
        [Tooltip("자갈 크기")]
        public Vector2 ChipSize;
        [Tooltip("자갈 밝기")]
        public float Tint;
        [Tooltip("자갈 회전")]
        public float Spin;
        [Tooltip("먼지색 비율")]
        public float DustBlend;
        [Tooltip("먼지 진하기")]
        public float DustAlpha;
        [Tooltip("먼지 낙하 속도")]
        public Vector2 DustFall;
        [Tooltip("먼지 크기")]
        public Vector2 DustSize;
        [Tooltip("먼지 수명")]
        public Vector2 DustLife;
    }
}
