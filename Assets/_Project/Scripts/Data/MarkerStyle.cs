using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>표시물 하나(단서, 출구)의 모양.</summary>
    [Serializable]
    public struct MarkerStyle
    {
        [Tooltip("표시물 색")]
        public Color Color;
        [Tooltip("보석 크기")]
        public float Size;
        [Tooltip("기둥 높이")]
        public float PillarHeight;
        [Tooltip("미니맵에서 다음 목표를 알리는 원의 색")]
        public Color MapRingColor;
    }
}
