using System;

namespace CaveEscape
{
    /// <summary>무기별 강도 (스탯 정의가 아니라 벽을 깨는 힘의 값). 강화를 산 비율에 따라 오른다.</summary>
    [Serializable]
    public struct WeaponStrength
    {
        public WeaponProfile Weapon;
        public float StrengthBase, StrengthGain;
    }
}
