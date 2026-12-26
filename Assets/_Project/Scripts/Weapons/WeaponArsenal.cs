using System.Collections.Generic;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>모든 무기의 강화 상태를 모아 두고, 무기로 찾아 준다.</summary>
    public sealed class WeaponArsenal : IWeaponUpgrades, ISaveable
    {
        readonly Dictionary<WeaponProfile, WeaponGrowth> _weapons = new();

        public WeaponArsenal(WeaponInventory inventory)
        {
            for (int i = 0; i < inventory.Count; i++)
            {
                WeaponProfile weapon = inventory.Get(i);
                if (weapon != null) _weapons[weapon] = new WeaponGrowth(weapon);
            }
        }

        public WeaponGrowth Of(WeaponProfile weapon) => _weapons[weapon];

        public WeaponBonus Bonus(WeaponProfile weapon) => Of(weapon).Bonus;
        public float Strength(WeaponProfile weapon) => Of(weapon).Strength;
        public float PushMultiplier(WeaponProfile weapon) => Of(weapon).Push;
        public int ComboNeed(RageData rule, WeaponProfile weapon) => Mathf.Max(GameData.Weapons.MinComboNeed, rule.ComboNeed - Bonus(weapon).ComboLess);

        public void Capture(SaveData data)
        {
            foreach (WeaponGrowth weapon in _weapons.Values) weapon.Capture(data);
        }

        public void Restore(SaveData data)
        {
            foreach (WeaponGrowth weapon in _weapons.Values) weapon.Restore(data);
        }

        public void ResetLevels()
        {
            foreach (WeaponGrowth weapon in _weapons.Values) weapon.ResetLevels();
        }

        public void MaxLevels()
        {
            foreach (WeaponGrowth weapon in _weapons.Values) weapon.MaxLevels();
        }
    }
}
