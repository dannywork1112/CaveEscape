using UnityEngine;

namespace CaveEscape
{
    /// <summary>파편, 먼지, 불꽃, 연기, 돌가루.</summary>
    public sealed class ParticleRules : ScriptableObject
    {
        [Tooltip("조각 파편")]
        public ChipParticles Chips;
        [Tooltip("먼지")]
        public DustParticles Dust;
        [Tooltip("불꽃")]
        public SparkParticles Sparks;
        [Tooltip("입구 연기")]
        public PuffParticles Puff;
        [Tooltip("무너질 때 떨어지는 돌가루")]
        public RubbleParticles Rubble;
        [Tooltip("흡입 줄기")]
        public ParticleLayer Suck;
        [Tooltip("옅어지기 시작하는 수명 비율")]
        public float FadeStart;
    }
}
