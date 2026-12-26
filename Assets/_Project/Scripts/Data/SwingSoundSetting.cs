using UnityEngine;

namespace CaveEscape
{
    /// <summary>무기를 휘두를 때 나는 소리.</summary>
    [System.Serializable]
    public sealed class SwingSoundSetting
    {
        [Tooltip("켜면 묵직한 휘두름 소리를 쓴다")]
        public bool Heavy;
        [Tooltip("소리 크기")]
        public float Volume = 0.3f;
        [Tooltip("음높이 (최소, 최대)")]
        public Vector2 Pitch = Vector2.one;
    }
}
