using UnityEngine;

namespace CaveEscape
{
    /// <summary>평타를 한 번 휘두를 때의 상황.</summary>
    public readonly struct SwingInfo
    {
        public readonly Ray Ray;
        public readonly StrikeValues Strike;
        public readonly float Strength;

        public SwingInfo(Ray ray, in StrikeValues strike, float strength)
        {
            Ray = ray;
            Strike = strike;
            Strength = strength;
        }
    }
}
