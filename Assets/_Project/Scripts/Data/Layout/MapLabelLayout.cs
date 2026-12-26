using UnityEngine;

namespace CaveEscape
{
    /// <summary>미니맵 글자와 깜빡임.</summary>
    [System.Serializable]
    public struct MapLabelLayout
    {
        [Tooltip("다음 단서 번호 칸")]
        public Vector2 ClueSize;
        [Tooltip("출구 글자 칸")]
        public Vector2 ExitSize;
        public int FontSize;
        public Color Color;
        [Tooltip("깜빡임의 중간값")]
        public float PulseBase;
        [Tooltip("깜빡임의 폭")]
        public float PulseRange;
    }
}
