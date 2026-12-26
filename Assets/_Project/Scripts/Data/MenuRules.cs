using UnityEngine;

namespace CaveEscape
{
    /// <summary>업그레이드 창과 무기 선택 휠.</summary>
    public sealed class MenuRules : ScriptableObject
    {
        [Tooltip("강화 한 줄 높이")]
        public float RowHeight;
        [Tooltip("열 너비")]
        public float ColumnWidth;
        [Tooltip("열 간격")]
        public float ColumnGap;
        [Tooltip("창 안쪽 여백")]
        public float Padding;
        [Tooltip("첫 줄까지 높이")]
        public float HeaderHeight;
        [Tooltip("아래 여백")]
        public float FooterHeight;
        [Tooltip("뒤 화면 어둡게")]
        public Color Backdrop;
        [Tooltip("줄 테두리")]
        public Color RowEdge;
        [Tooltip("가상 커서가 움직이는 반경")]
        public float WheelCursorRadius;
        [Tooltip("선택하지 않는 반경")]
        public float WheelDeadZone;
        [Tooltip("마우스 이동 배율")]
        public float WheelSensitivity;
        [Tooltip("칸이 놓이는 반지름")]
        public float WheelTileRadius;
        [Tooltip("칸 크기")]
        public Vector2 WheelTileSize;
        [Tooltip("강화 옵션별 표시 이름")]
        public EffectName[] EffectNames;
    }
}
