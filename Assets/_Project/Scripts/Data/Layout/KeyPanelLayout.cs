using UnityEngine;

namespace CaveEscape
{
    /// <summary>왼쪽 아래 조작 안내.</summary>
    [System.Serializable]
    public struct KeyPanelLayout
    {
        [Tooltip("좌우 여백")]
        public float Padding;
        [Tooltip("위 여백")]
        public float TopPadding;
        [Tooltip("키 목록 외의 높이")]
        public float BaseHeight;
        [Tooltip("기술 안내가 차지하는 높이")]
        public float SpecialRow;
        public float SpecialHeight;
        public int SpecialSize;
        [Tooltip("아래에서 판매 안내까지")]
        public float GuideBottom;
        public float GuideHeight;
        public int GuideSize;
    }
}
