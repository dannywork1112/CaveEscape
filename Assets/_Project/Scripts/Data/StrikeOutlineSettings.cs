using UnityEngine;

namespace CaveEscape
{
    /// <summary>타격 범위 표시 선의 모양.</summary>
    [System.Serializable]
    public class StrikeOutlineSettings
    {
        [Tooltip("카메라를 향한 겉면의 테두리만 그린다. 끄면 블록마다 상자 전체를 그린다")]
        public bool FrontOnly;
        [Tooltip("조준한 블록 기준 시선 방향으로 앞뒤 몇 칸 안까지 그릴지. 0이면 제한 없음")]
        [Range(0, 12)] public int ShowCells;
        [Tooltip("선 굵기. 블록 한 칸 크기에 대한 비율")]
        [Range(0.01f, 0.15f)] public float LineWidth;
        [Tooltip("조준한 블록 선이 다른 선보다 굵은 배수")]
        [Range(1f, 3f)] public float TargetThickness;
    }
}
