using UnityEngine;

namespace CaveEscape
{
    /// <summary>벽 종류 하나의 설정.</summary>
    [System.Serializable]
    public sealed class WallTier
    {
        [Tooltip("이름")]
        public string NameKey;
        public string Name => StringTable.Get(NameKey);
        [Tooltip("깨는 데 필요한 타격 강도")]
        public float RequiredStrength;
        [Tooltip("시작방에서 이 거리부터 (설계 칸)")]
        public float StartDistance;
        [Tooltip("블록 색")]
        public Color Color;
        [Tooltip("미니맵 색")]
        public Color MapColor;
        [Tooltip("한 번의 타격에서 받는 피해 비율. 단단할수록 작다")]
        public float DamageRate;
        [Tooltip("이 벽이 있는 방의 수정과 조명 색")]
        public Color GlowColor;
        [Tooltip("타격할 때 튀는 불꽃 수")]
        public int Sparks;
        [Tooltip("타격 순간의 조명 색")]
        public Color HitLightColor;
        [Tooltip("타격음")]
        public ImpactSound HitSound;
    }
}
