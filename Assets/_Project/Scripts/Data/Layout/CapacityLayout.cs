using UnityEngine;

namespace CaveEscape
{
    /// <summary>조준점 둘레 용량 게이지.</summary>
    [System.Serializable]
    public struct CapacityLayout
    {
        [Tooltip("바탕 고리 그림")]
        public Texture2D Track;
        [Tooltip("채움 시트")]
        public Texture2D Fill;
        [Tooltip("시트의 칸 수")]
        public int Frames;
        [Tooltip("시트의 가로 칸 수")]
        public int Columns;
        [Tooltip("그림이 없을 때 점 크기")]
        public float DotSize;
        public float DotOutline;
    }
}
