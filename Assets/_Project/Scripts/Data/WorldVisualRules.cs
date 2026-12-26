using UnityEngine;

namespace CaveEscape
{
    /// <summary>청소기 모델, 분쇄기 모양, 범위와 조각 표시선.</summary>
    public sealed class WorldVisualRules : ScriptableObject
    {
        [Tooltip("청소기 입구 색")]
        public Color VacuumMouthColor;
        [Tooltip("목 색")]
        public Color VacuumNeckColor;
        [Tooltip("몸통 색")]
        public Color VacuumBodyColor;
        [Tooltip("통 색")]
        public Color VacuumTankColor;
        [Tooltip("입구 (길이, 지름)")]
        public Vector2 VacuumMouth;
        [Tooltip("목 (길이, 지름)")]
        public Vector2 VacuumNeck;
        [Tooltip("몸통 (길이, 지름)")]
        public Vector2 VacuumBody;
        [Tooltip("입구에서 통까지")]
        public Vector3 VacuumTankOffset;
        [Tooltip("통 크기")]
        public Vector3 VacuumTankSize;
        [Tooltip("분쇄기 테두리 색")]
        public Color CrusherFrameColor;
        [Tooltip("분쇄기 바닥 색")]
        public Color CrusherFloorColor;
        [Tooltip("분쇄 날 색")]
        public Color CrusherBladeColor;
        [Tooltip("위치를 알리는 기둥 색")]
        public Color CrusherPillarColor;
        [Tooltip("바닥 두께")]
        public float CrusherFloorHeight;
        [Tooltip("테두리 너비")]
        public float CrusherRimWidth;
        [Tooltip("테두리 높이")]
        public float CrusherRimHeight;
        [Tooltip("가운데 날 양옆의 날 수")]
        public int CrusherBladeSides;
        [Tooltip("날 간격 (입구 반너비 비율)")]
        public float CrusherBladeSpacing;
        [Tooltip("날 너비")]
        public float CrusherBladeWidth;
        [Tooltip("날 높이")]
        public float CrusherBladeHeight;
        [Tooltip("입구에서 기둥까지")]
        public float CrusherPillarGap;
        [Tooltip("기둥 크기")]
        public Vector3 CrusherPillarSize;
        [Tooltip("흡입 범위 안 조각의 선 색")]
        public Color PieceOutlineColor;
        [Tooltip("조각보다 크게 그리는 비율")]
        public float PieceOutlineScale;
        [Tooltip("선 굵기 (조각 크기 비율)")]
        public float PieceOutlineWidth;
        [Tooltip("선 최소 굵기")]
        public float PieceOutlineMinWidth;
        [Tooltip("부서질 블록의 선 색")]
        public Color StrikeRangeColor;
        [Tooltip("가려진 선의 진하기")]
        public float StrikeRangeHiddenAlpha;
        [Tooltip("조준한 블록의 선 색")]
        public Color StrikeTargetColor;
        [Tooltip("가려진 조준선의 진하기")]
        public float StrikeTargetHiddenAlpha;
        [Tooltip("블록보다 크게 그리는 비율")]
        public float StrikeOutlineScale;
        [Tooltip("선 최소 굵기")]
        public float StrikeMinWidth;
        [Tooltip("타격 범위 선의 표시 방식과 굵기")]
        public StrikeOutlineSettings StrikeOutline;
        [Tooltip("흡입 범위 면 색")]
        public Color ConeFillColor;
        [Tooltip("흡입 범위 선 색")]
        public Color ConeLineColor;
        [Tooltip("원뿔의 분할 수")]
        public int ConeSegments;
        [Tooltip("거리 눈금 고리 수")]
        public int ConeRings;
        [Tooltip("눈에서 끝까지의 선 수")]
        public int ConeGenerators;
        [Tooltip("고리 굵기 (m)")]
        public float ConeRingWidth;
        [Tooltip("선 굵기 (m)")]
        public float ConeLineWidth;
    }
}
