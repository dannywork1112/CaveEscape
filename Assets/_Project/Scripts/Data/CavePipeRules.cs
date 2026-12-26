using UnityEngine;

namespace CaveEscape
{
    /// <summary>파이프 설치대의 비용, 거리, 모양, 안내 문구.</summary>
    public sealed class CavePipeRules : ScriptableObject
    {
        [Tooltip("설치대가 있는 방과 설치 비용")]
        public PipeSite[] Sites;

        /// <summary>그 방의 설치 비용. 설치대가 없으면 0.</summary>
        public int CostOf(int room)
        {
            foreach (PipeSite site in Sites)
                if (site.Room == room) return site.Cost;
            return 0;
        }
        [Tooltip("설치대를 쓸 수 있는 거리 (m)")]
        public float Reach;
        [Tooltip("설치대를 쓸 수 있는 높이 차 (m)")]
        public float HeightTolerance;
        [Tooltip("방 가운데에서 설치대까지 (m, +x)")]
        public float PadOffset;
        [Tooltip("장식이 비켜야 하는 반경 (m)")]
        public float KeepClear;
        [Tooltip("꺼진 부품")]
        public SurfaceLook Off;
        [Tooltip("켜진 부품")]
        public SurfaceLook On;
        [Tooltip("바닥 격자")]
        public SurfaceLook Grate;
        [Tooltip("테두리 너비")]
        public float RimWidth;
        [Tooltip("테두리 높이")]
        public float RimHeight;
        [Tooltip("바닥 격자 두께")]
        public float GrateHeight;
        [Tooltip("입구에서 파이프까지")]
        public float ColumnGap;
        [Tooltip("파이프 굵기")]
        public float ColumnDiameter;
        [Tooltip("천장 위로 더 올라가는 길이")]
        public float ColumnAboveCeiling;
        [Tooltip("파이프 띠 수")]
        public int BandCount;
        [Tooltip("첫 띠 높이")]
        public float BandStart;
        [Tooltip("띠 간격")]
        public float BandSpacing;
        [Tooltip("띠 너비")]
        public float BandWidth;
        [Tooltip("띠 두께")]
        public float BandThickness;
        [Tooltip("빛 높이")]
        public float LightHeight;
        [Tooltip("빛 범위")]
        public float LightRange;
        [Tooltip("빛 세기")]
        public float LightIntensity;
        [Tooltip("빛 색")]
        public Color LightColor;
        [Tooltip("미니맵의 파이프 색")]
        public Color MapColor;
        [Tooltip("미니맵 선 두께")]
        public float MapLineWidth;
        [Tooltip("미니맵 점 크기")]
        public float MapDotSize;
        [Tooltip("화면 중앙에서 안내까지 (px)")]
        public float PromptOffsetY;
        [Tooltip("안내 글자 크기")]
        public int PromptFontSize;
        [Tooltip("거절 안내 시간")]
        public float HintSeconds;
        [Tooltip("설치 안내 시간")]
        public float InstalledSeconds;
    }
}
