using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>검기 한 발의 모양과 위력.</summary>
    [Serializable]
    public struct WaveShape
    {
        [Tooltip("좌우 폭 (m)")]
        public float Width;
        [Tooltip("위아래 두께 (m). 초승달의 부피")]
        public float Thickness;
        [Tooltip("가운데가 앞으로 볼록한 길이 (m). 양 끝이 그만큼 뒤에 있다")]
        public float Curve;
        [Tooltip("날아가는 속도 (m/s)")]
        public float Speed;
        [Tooltip("날아가는 거리 (m)")]
        public float Range;
        [Tooltip("벽에 입히는 피해 배율")]
        public float Power;
        [Tooltip("한 발에서 조각이 떨어지는 최대 칸 수 (조각이 한꺼번에 너무 많이 생기지 않게)")]
        public int MaxCells;
        [Tooltip("켜면 한도를 넘어도 끝까지 부순다. 넘은 칸은 조각 없이 사라진다")]
        public bool Pierce;
        public Color Color;
    }
}
