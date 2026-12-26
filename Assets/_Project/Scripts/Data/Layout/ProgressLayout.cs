using UnityEngine;

namespace CaveEscape
{
    /// <summary>단서 진행 칸과 안내 상자.</summary>
    [System.Serializable]
    public struct ProgressLayout
    {
        public TextSlot Title;
        public TextSlot Strength;
        public Rect Pips;
        [Tooltip("안내 상자 안쪽 여백")]
        public Vector2 HintPadding;
    }
}
