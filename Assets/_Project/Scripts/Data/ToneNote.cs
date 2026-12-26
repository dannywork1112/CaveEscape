using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>알림음의 음 하나.</summary>
    [Serializable]
    public struct ToneNote
    {
        [Tooltip("음 높이 (Hz)")]
        public float Frequency;
        [Tooltip("시작하는 시각 (초)")]
        public float Start;
    }
}
