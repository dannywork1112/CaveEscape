using System;
using System.Collections.Generic;

namespace CaveEscape
{
    /// <summary>가진 무기와 지금 든 것(무기 또는 청소기).</summary>
    public sealed class WeaponInventory : ISaveable
    {
        readonly WeaponProfile[] _weapons;
        readonly HashSet<WeaponProfile> _owned = new();

        public WeaponInventory(WeaponProfile[] weapons)
        {
            _weapons = weapons ?? Array.Empty<WeaponProfile>();
            GiveStarter();
        }

        /// <summary>지금 든 무기 번호. 청소기를 들어도 마지막 무기 번호를 유지한다.</summary>
        public int Slot { get; private set; }
        public bool VacuumEquipped { get; private set; }
        public int Count => _weapons.Length;

        public WeaponProfile Current => Get(Slot) != null ? Get(Slot) : Get(0);

        public WeaponProfile Get(int slot) => slot >= 0 && slot < _weapons.Length ? _weapons[slot] : null;
        public bool Has(WeaponProfile weapon) => _owned.Contains(weapon);
        public bool Owns(int slot) => Get(slot) != null && _owned.Contains(Get(slot));

        /// <summary>처음 얻었으면 true.</summary>
        public bool Add(WeaponProfile weapon) => weapon != null && _owned.Add(weapon);

        public void AddAll()
        {
            foreach (WeaponProfile weapon in _weapons) Add(weapon);
        }

        public int IndexOf(WeaponProfile weapon) => Array.IndexOf(_weapons, weapon);

        public void Equip(int slot)
        {
            if (!Owns(slot)) return;
            Slot = slot;
            VacuumEquipped = false;
        }

        public void EquipVacuum() => VacuumEquipped = true;

        /// <summary>첫 번째 무기만 가진 처음 상태로 되돌린다.</summary>
        public void Reset()
        {
            _owned.Clear();
            Slot = 0;
            VacuumEquipped = false;
            GiveStarter();
        }

        public void Capture(SaveData data)
        {
            var names = new List<string>();
            foreach (WeaponProfile weapon in _owned) names.Add(weapon.name);
            data.Weapons = names.ToArray();
            data.WeaponSlot = Slot;
            data.VacuumEquipped = VacuumEquipped;
        }

        public void Restore(SaveData data)
        {
            Reset();
            foreach (WeaponProfile weapon in _weapons)
                if (weapon != null && Array.IndexOf(data.Weapons, weapon.name) >= 0) Add(weapon);
            Equip(data.WeaponSlot);
            if (data.VacuumEquipped) EquipVacuum();
        }

        void GiveStarter() => Add(Get(0));
    }
}
