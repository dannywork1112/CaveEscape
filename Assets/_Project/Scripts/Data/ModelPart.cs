using UnityEngine;

namespace CaveEscape
{
    /// <summary>임시 모델의 상자 부품 하나.</summary>
    [System.Serializable]
    public sealed class ModelPart
    {
        [Tooltip("부품 이름 (구분용)")]
        public string Name;
        public Vector3 Position;
        public Vector3 Scale;
        public Color Color;
        [Tooltip("버프 중에 빛나는 부품")]
        public bool Glows;
    }
}
