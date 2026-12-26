using UnityEngine;

namespace CaveEscape
{
    /// <summary>화면 UI의 색.</summary>
    public sealed class UiTheme : ScriptableObject
    {
        [Tooltip("외곽선, 글자 그림자")]
        public Color Ink;
        [Tooltip("창 바탕")]
        public Color PanelFill;
        [Tooltip("밝은 칸")]
        public Color PanelLight;
        [Tooltip("어두운 칸")]
        public Color PanelDark;
        [Tooltip("기본 테두리")]
        public Color EdgeDefault;
        [Tooltip("글자")]
        public Color Text;
        [Tooltip("흐린 글자")]
        public Color Dim;
        [Tooltip("강조")]
        public Color Accent;
        [Tooltip("좋음")]
        public Color Good;
        [Tooltip("나쁨")]
        public Color Bad;
        [Tooltip("정보")]
        public Color Info;
        [Tooltip("창 그림자")]
        public Color Shadow;
        [Tooltip("막대 바탕")]
        public Color BarBack;
        [Tooltip("아직 못 산 레벨 칸")]
        public Color PipLocked;
        [Tooltip("상한 밖 레벨 칸")]
        public Color PipEmpty;
        [Tooltip("못 누르는 단추 테두리")]
        public Color DisabledEdge;
        [Tooltip("용량 점 게이지의 빈 점")]
        public Color DotEmpty;
        [Tooltip("용량 점 게이지의 점 외곽선")]
        public Color DotEdge;
        [Tooltip("막대 광택의 밝기")]
        public float BarShineMix;
        [Tooltip("레벨 칸 광택의 밝기")]
        public float PipShineMix;
    }
}
