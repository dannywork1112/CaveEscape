using UnityEngine;

namespace CaveEscape
{
    /// <summary>입자 시스템 하나의 설정.</summary>
    [System.Serializable]
    public sealed class ParticleLayer
    {
        [Tooltip("최대 개수")]
        public int Max;
        [Tooltip("중력 배수")]
        public float Gravity;
        [Tooltip("화면 높이 대비 최대 크기")]
        public float MaxScreenSize;
        [Tooltip("늘어남 (길이, 속도 비례). 0이면 늘이지 않음")]
        public Vector2 Stretch;
        [Tooltip("수명 동안 크기 배수 (처음, 끝). 0이면 변화 없음")]
        public Vector2 Growth;
    }
}
