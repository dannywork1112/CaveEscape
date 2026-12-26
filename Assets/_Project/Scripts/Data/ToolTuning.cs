using UnityEngine;

namespace CaveEscape
{
    /// <summary>청소기 조준, 입력 지연 수치.</summary>
    public sealed class ToolTuning : ScriptableObject
    {
        [Tooltip("처음에 청소기 입구가 향하는 조준선 위의 거리 (m)")]
        public float AimStartDistance;
        [Tooltip("지형을 따라갈 때 조준 거리 최소값 (m)")]
        public float AimMinDistance;
        [Tooltip("지형을 따라갈 때 조준 거리 최대값 (m)")]
        public float AimMaxDistance;
        [Tooltip("조준 거리가 따라가는 빠르기")]
        public float AimFollowSpeed;
        [Tooltip("내뿜는 방향의 조준 거리 최소값 (m)")]
        public float BlowMinDistance;
        [Tooltip("내뿜는 방향의 조준 거리 최대값 (m)")]
        public float BlowMaxDistance;
        [Tooltip("조준선이 닿지 않을 때의 거리 (m)")]
        public float BlowDefaultDistance;
        [Tooltip("메뉴를 닫거나 마우스를 잠근 뒤 타격까지의 지연 (초)")]
        public float InputResumeDelay;
    }
}
