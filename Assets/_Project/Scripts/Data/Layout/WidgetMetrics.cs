using UnityEngine;

namespace CaveEscape
{
    /// <summary>PixelUi 부품의 치수.</summary>
    [System.Serializable]
    public struct WidgetMetrics
    {
        [Tooltip("깎는 모서리")]
        public float Notch;
        [Tooltip("칸 테두리 두께")]
        public float BoxBorder;
        [Tooltip("창 그림자 거리")]
        public float PanelShadowOffset;
        [Tooltip("글자 그림자 거리")]
        public float TextShadowOffset;
        [Tooltip("글자 그림자 진하기")]
        public float TextShadowAlpha;
        [Tooltip("안내 상자 여백")]
        public Vector2 ToastPadding;
        [Tooltip("안내 글자 기본 크기")]
        public int ToastFontSize;
        [Tooltip("막대 테두리")]
        public float BarBorder;
        [Tooltip("막대 윗면 광택 두께")]
        public float BarShine;
        [Tooltip("막대 칸 사이")]
        public float BarCellGap;
        [Tooltip("레벨 칸 사이")]
        public float PipGap;
        [Tooltip("레벨 칸 테두리")]
        public float PipBorder;
        [Tooltip("단추 글자 기본 크기")]
        public int ButtonFontSize;
        [Tooltip("올려놓은 단추 글자가 올라가는 값")]
        public float ButtonPressLift;
        [Tooltip("키 설명 글자 크기")]
        public int KeyFontSize;
        [Tooltip("키 모양 안 글자를 줄이는 값")]
        public int KeyCapFontShrink;
        [Tooltip("키 안내 줄 높이")]
        public float KeyRowHeight;
        [Tooltip("키 안내 사이")]
        public float KeyGap;
        [Tooltip("키 모양 높이")]
        public float KeyCapHeight;
        [Tooltip("키 모양 최소 너비")]
        public float KeyCapMinWidth;
        [Tooltip("키 모양 좌우 여백")]
        public float KeyCapPadding;
        [Tooltip("키와 설명 사이")]
        public float KeyDescGap;
        [Tooltip("설명 칸의 여유 너비")]
        public float KeyDescExtra;
        [Tooltip("화면 중앙에서 알림까지 위로 올린 거리")]
        public float NoticeOffsetY;
    }
}
