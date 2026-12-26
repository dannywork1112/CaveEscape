using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>깜빡이는 화면 테두리 색.</summary>
    [Serializable]
    public struct TintLook
    {
        public float PulseSpeed;
        public Color Color;
        public float Alpha;
    }
}
