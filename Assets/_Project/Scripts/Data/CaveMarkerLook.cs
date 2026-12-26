using UnityEngine;

namespace CaveEscape
{
    /// <summary>단서와 출구 표시물, 미니맵의 모양.</summary>
    public sealed class CaveMarkerLook : ScriptableObject
    {
        [Header("단서와 출구")]
        public MarkerStyle Clue;
        public MarkerStyle Exit;

        [Header("표시물 공통")]
        [Tooltip("기둥 굵기")]
        public float PillarWidth;
        [Tooltip("표시물 발광 세기")]
        public float Emission;
        [Tooltip("보석 높이")]
        public float GemHeight;
        [Tooltip("보석 기울기")]
        public float GemTilt;
        [Tooltip("보석 처음 방향")]
        public float GemYaw;
        [Tooltip("보석 회전 (도/초)")]
        public float SpinSpeed;
        [Tooltip("보석이 오르내리는 빠르기")]
        public float BobSpeed;
        [Tooltip("보석이 오르내리는 높이")]
        public float BobHeight;
        [Tooltip("빛 높이")]
        public float GlowHeight;
        [Tooltip("빛 범위")]
        public float GlowRange;
        [Tooltip("빛 세기")]
        public float GlowIntensity;
        [Tooltip("미니맵 너비 (px)")]
        public float MapWidth;
        [Tooltip("미니맵 높이 (px)")]
        public float MapHeight;
        [Tooltip("화면 가장자리 여백")]
        public float MapMargin;
        [Tooltip("테두리 두께")]
        public float MapFrame;
        [Tooltip("미니맵이 보여 주는 높이 (m)")]
        public float SliceHeight;
        [Tooltip("미니맵을 다시 그리는 간격 (초)")]
        public float RefreshInterval;
        [Tooltip("가 본 곳으로 치는 반경 (m)")]
        public float RevealRadius;
        [Tooltip("가 보지 않은 곳")]
        public Color UnseenColor;
        [Tooltip("빈 곳")]
        public Color OpenColor;
        [Tooltip("얻은 단서 점")]
        public Color FoundColor;
        [Tooltip("얻은 단서 점 크기")]
        public float FoundDotSize;
        [Tooltip("목표 원 크기")]
        public float TargetSize;
        [Tooltip("목표 원이 커지는 양")]
        public float TargetPulseSize;
        [Tooltip("목표 원 깜빡임 빠르기")]
        public float TargetPulseSpeed;
        [Tooltip("플레이어 표시")]
        public Color PlayerColor;
        [Tooltip("바라보는 쪽 표시")]
        public Color PlayerTipColor;
        [Tooltip("플레이어 표시 너비")]
        public float PlayerMarkSize;
    }
}
