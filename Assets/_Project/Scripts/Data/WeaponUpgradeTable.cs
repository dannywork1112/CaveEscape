using UnityEngine;

namespace CaveEscape
{
    /// <summary>무기 강화 가격표. 목록의 순서가 업그레이드 창의 순서다.</summary>
    [CreateAssetMenu(menuName = "CaveEscape/Weapon Upgrade Table", fileName = "WeaponUpgradeTable")]
    public sealed class WeaponUpgradeTable : ScriptableObject
    {
        [Tooltip("살 때마다 비용에 곱하는 배율")]
        public float CostGrowth;
        [Tooltip("모두 샀을 때 조각이 튀는 힘의 추가 비율")]
        public float PushAtMax;
        public float MinAttackInterval;
        public int MinComboNeed;
        public WeaponStrength[] Weapons;
        public WeaponItem[] Items;

        public WeaponStrength StrengthOf(WeaponProfile weapon)
        {
            foreach (WeaponStrength strength in Weapons)
                if (strength.Weapon == weapon) return strength;
            return default;
        }
    }
}
