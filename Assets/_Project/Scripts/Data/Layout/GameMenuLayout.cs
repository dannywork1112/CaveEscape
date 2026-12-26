using UnityEngine;

namespace CaveEscape
{
    /// <summary>처음 화면, 일시정지 메뉴, 설정 창의 배치와 선택지.</summary>
    [System.Serializable]
    public sealed class GameMenuLayout
    {
        [Tooltip("창 너비")]
        public float Width = 420f;
        [Tooltip("창 안쪽 여백")]
        public float Padding = 28f;
        [Tooltip("제목 칸 높이")]
        public float TitleHeight = 80f;
        [Tooltip("제목 글자 크기")]
        public int TitleFontSize = 40;
        [Tooltip("단추 높이")]
        public float ButtonHeight = 48f;
        [Tooltip("단추 사이")]
        public float ButtonGap = 12f;
        [Tooltip("단추 글자 크기")]
        public int ButtonFontSize = 20;
        [Tooltip("처음 화면에서 뒤를 덮는 색")]
        public Color TitleBackdrop = new(0.04f, 0.03f, 0.07f, 0.92f);
        [Tooltip("설정에서 고를 수 있는 프레임 제한. 0은 모니터 주사율, -1은 제한 없음")]
        public int[] FrameLimits = { 0, 60, 120, 144, 240, -1 };
        [Tooltip("메뉴를 열었거나 창이 뒤로 갔을 때의 프레임 제한")]
        public int IdleFrameLimit = 60;
        [Tooltip("설정에서 고를 수 있는 가장 낮은 화면 높이")]
        public int MinResolutionHeight = 720;
        [Tooltip("펼친 목록의 항목 높이")]
        public float OptionHeight = 36f;
        [Tooltip("펼친 목록의 글자 크기")]
        public int OptionFontSize = 17;
    }
}
