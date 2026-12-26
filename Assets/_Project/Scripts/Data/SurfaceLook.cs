using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>부품 표면 하나의 재질 값.</summary>
    [Serializable]
    public struct SurfaceLook
    {
        public Color Color;
        public float Smoothness;
        [Tooltip("발광색. 검정이면 빛나지 않는다")]
        public Color Emission;
        public float EmissionPower;
    }
}
