using UnityEngine;

namespace CaveEscape
{
    /// <summary>업그레이드 창. 가로 위치는 안쪽 여백을 뺀 영역 기준.</summary>
    [System.Serializable]
    public struct MenuLayout
    {
        public TextSlot Title;
        public TextSlot Money;
        public Rect Divider;
        public float TabTop;
        public Vector2 TabSize;
        public float TabGap;
        public int TabFontSize;
        [Tooltip("두 열의 제목")]
        public TextSlot Header;
        [Tooltip("줄 사이")]
        public float RowSpacing;
        public Vector2 CloseSize;
        [Tooltip("왼쪽, 아래에서의 거리")]
        public Vector2 CloseInset;
        [Tooltip("여기부터는 한 줄 기준")]
        public TextSlot RowName;
        public TextSlot RowLevel;
        public Rect RowPips;
        [Tooltip("단계 하나의 최대 너비")]
        public float PipStep;
        public TextSlot RowValue;
        public TextSlot RowButton;
    }
}
