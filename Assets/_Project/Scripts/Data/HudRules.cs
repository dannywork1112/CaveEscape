using UnityEngine;

namespace CaveEscape
{
    /// <summary>항상 보이는 화면 표시의 배치와 문구.</summary>
    public sealed class HudRules : ScriptableObject
    {
        [Tooltip("화면 가장자리 여백")]
        public float Margin;
        [Tooltip("왼쪽 위 상태판 크기")]
        public Vector2 StatusPanelSize;
        [Tooltip("적재 막대 칸 수")]
        public int LoadSegments;
        [Tooltip("거의 가득 참으로 보는 비율")]
        public float NearFull;
        [Tooltip("조작 안내 최대 너비")]
        public float KeyPanelMaxWidth;
        [Tooltip("조준점 둘레 게이지 크기")]
        public float GaugeSize;
        [Tooltip("거의 가득 찼을 때 깜빡임")]
        public float GaugeBlinkSpeed;
        [Tooltip("깜빡일 때 색")]
        public Color GaugeBlinkColor;
        [Tooltip("그림이 없을 때 점 고리 반지름")]
        public float DotRadius;
        [Tooltip("점 수")]
        public int DotCount;
        [Tooltip("가득 참 안내 위치")]
        public float FullToastOffsetY;
        [Tooltip("안내 글자 크기")]
        public int FullFontSize;
        [Tooltip("번 돈을 띄우는 간격 (초)")]
        public float PopupInterval;
        [Tooltip("떠 있는 시간 (초)")]
        public float PopupLife;
        [Tooltip("좌우로 흩어지는 폭")]
        public float PopupSpread;
        [Tooltip("글자 크기 (처음, 다 커진 뒤)")]
        public Vector2 PopupFontSize;
        [Tooltip("단서 진행 칸 크기")]
        public Vector2 ProgressPanelSize;
        [Tooltip("안내 상자 크기")]
        public Vector2 HintBoxSize;
        [Tooltip("진행 칸과 안내 상자 사이")]
        public float HintGap;
        [Tooltip("안내 글자 크기")]
        public int HintFontSize;
        [Tooltip("조준점에서 조사 안내까지")]
        public float PromptOffsetY;
        [Tooltip("탈출 화면 창 크기")]
        public Vector2 ClearBoxSize;
        [Tooltip("탈출 화면 어둡게")]
        public Color ClearBackdrop;
        [Tooltip("탈출 제목 크기")]
        public int ClearTitleSize;
    }
}
