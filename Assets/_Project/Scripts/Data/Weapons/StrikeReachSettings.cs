using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>타격 거리와 간격 설정.</summary>
    [Serializable]
    public class StrikeReachSettings
    {
        [Tooltip("타격 가능 거리 (m). 카메라에서 이 거리 안에 있는 블록만 때릴 수 있다 (1인칭)")]
        [Range(1f, 30f)] public float Range = 6f;
        [Tooltip("누르고 있을 때 타격 간격 (초)")]
        [Range(0.05f, 1f)] public float Interval = 0.15f;
    }
}
