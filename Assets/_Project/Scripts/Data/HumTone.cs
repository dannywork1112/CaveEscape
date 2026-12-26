using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>반복 소리의 웅웅거리는 성분 하나.</summary>
    [Serializable]
    public struct HumTone
    {
        [Tooltip("주파수 (Hz)")]
        public float Frequency;
        [Tooltip("크기")]
        public float Level;
    }
}
