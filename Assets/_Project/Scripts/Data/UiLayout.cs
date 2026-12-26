using UnityEngine;

namespace CaveEscape
{
    /// <summary>화면 UI의 세부 배치. 색은 <see cref="UiTheme"/>, 문구는 각 규칙 에셋에 있다.</summary>
    public sealed class UiLayout : ScriptableObject
    {
        [Tooltip("UI 치수의 기준 화면 크기. 너비와 높이 중 더 빠듯한 쪽에 맞춰 키우거나 줄인다. 값을 낮추면 UI가 커진다")]
        public Vector2 ReferenceSize = new(1920f, 1080f);
        [Tooltip("작은 화면에서도 글자가 읽히도록 이 배율 아래로는 줄이지 않는다")]
        public float MinScale = 0.75f;
        [Tooltip("PixelUi 부품의 치수")]
        public WidgetMetrics Widgets;
        [Tooltip("조준점")]
        public CrosshairLayout Crosshair;
        [Tooltip("왼쪽 위 상태판")]
        public StatusLayout Status;
        [Tooltip("왼쪽 아래 조작 안내")]
        public KeyPanelLayout KeyPanel;
        [Tooltip("단서 진행 칸과 안내 상자")]
        public ProgressLayout Progress;
        [Tooltip("탈출 화면. 높이 위치는 창 위쪽 기준")]
        public ClearLayout Clear;
        [Tooltip("업그레이드 창. 가로 위치는 안쪽 여백을 뺀 영역 기준")]
        public MenuLayout Menu;
        [Tooltip("무기 선택 휠")]
        public WheelLayout Wheel;
        [Tooltip("조준점 둘레 용량 게이지")]
        public CapacityLayout Capacity;
        [Tooltip("미니맵 글자와 깜빡임")]
        public MapLabelLayout MapLabel;
        [Tooltip("판매 금액 표시의 움직임")]
        public PopupLayout Popup;
        [Tooltip("처음 화면, 일시정지, 설정")]
        public GameMenuLayout GameMenu = new();
    }
}
