using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>지속되는 화면 분위기 하나의 렌즈 값.</summary>
    [Serializable]
    public struct MoodLook
    {
        [Tooltip("시야각 변화량")]
        public float Fov;
        [Tooltip("색 번짐 세기")]
        public float Chroma;
        [Tooltip("분위기가 바뀌는 빠르기")]
        public float Speed;
    }
}
