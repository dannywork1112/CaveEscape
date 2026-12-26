using UnityEngine;

namespace CaveEscape
{
    /// <summary>글자 칸 하나: 부모 창 안의 위치와 글자 크기.</summary>
    [System.Serializable]
    public struct TextSlot
    {
        [Tooltip("x가 음수면 오른쪽 끝 기준, width가 0 이하면 오른쪽 끝에서 그만큼 남긴다")]
        public Rect Area;
        public int Size;

        /// <summary>parent 안에서의 실제 위치.</summary>
        public Rect In(Rect parent) => LayoutMath.Place(parent, Area);
    }
}
