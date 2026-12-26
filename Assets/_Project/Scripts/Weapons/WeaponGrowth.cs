using System.Collections.Generic;
using Unity.Mathematics;

namespace CaveEscape
{
    /// <summary>무기 하나의 강화 상태. 항목은 강화 표에서 가져오고 단계는 스스로 가진다.</summary>
    public sealed class WeaponGrowth : IUpgradable
    {
        readonly WeaponItem[] _items;
        readonly UpgradeStat[] _stats;
        readonly UpgradeLevels _levels;

        public WeaponGrowth(WeaponProfile weapon)
        {
            Profile = weapon;
            var items = new List<WeaponItem>();
            foreach (WeaponItem item in WeaponUpgrades.Items)
                if (item.Weapon == weapon) items.Add(item);

            _items = items.ToArray();
            _stats = new UpgradeStat[_items.Length];
            for (int i = 0; i < _items.Length; i++)
                _stats[i] = new UpgradeStat { NameKey = _items[i].NameKey, MaxLevel = _items[i].Max, BaseCost = _items[i].BaseCost, CostGrowth = GameData.Weapons.CostGrowth };
            _levels = new UpgradeLevels(_items.Length);
        }

        public WeaponProfile Profile { get; }
        public int Count => _items.Length;
        public WeaponItem Item(int item) => _items[item];
        public UpgradeStat Stat(int item) => _stats[item];
        public int Level(int item) => _levels[item];

        public int Cap(int item, int clues)
        {
            int need = Required(item);
            if (need >= 0 && _levels[need] == 0) return 0; // 기반 기술을 먼저 사야 보인다
            return _items[item].Cap(clues);
        }

        public void Raise(int item) => _levels.Raise(item);
        public void ResetLevels() => _levels.Clear();

        public void Capture(SaveData data)
        {
            for (int i = 0; i < _items.Length; i++)
                data.Upgrades.Add(new SavedUpgrade { Owner = Profile.name, Item = _items[i].Kind.ToString(), Level = _levels[i] });
        }

        public void Restore(SaveData data)
        {
            foreach (SavedUpgrade saved in data.Upgrades)
            {
                if (saved.Owner != Profile.name) continue;
                for (int i = 0; i < _items.Length; i++)
                    if (_items[i].Kind.ToString() == saved.Item) _levels.Set(i, math.min(saved.Level, _stats[i].MaxLevel));
            }
        }

        public void MaxLevels()
        {
            for (int i = 0; i < _items.Length; i++) _levels.Set(i, _stats[i].MaxLevel);
        }

        /// <summary>깨는 강도. 이 무기에서 산 비율에 따라 오른다.</summary>
        public float Strength
        {
            get
            {
                WeaponStrength strength = GameData.Weapons.StrengthOf(Profile);
                return strength.StrengthBase + strength.StrengthGain * Progress;
            }
        }

        /// <summary>조각이 튀는 힘의 배율.</summary>
        public float Push => 1f + GameData.Weapons.PushAtMax * Progress;

        public WeaponBonus Bonus
        {
            get
            {
                var bonus = new WeaponBonus();
                // 먼저 모든 항목의 0단계 값을 채우고, 이 무기에서 산 단계로 덮어쓴다.
                foreach (WeaponItem item in WeaponUpgrades.Items) WeaponUpgrades.Apply(ref bonus, item, 0);
                for (int i = 0; i < _items.Length; i++) WeaponUpgrades.Apply(ref bonus, _items[i], _levels[i]);
                return bonus;
            }
        }

        float Progress
        {
            get
            {
                int bought = 0, total = 0;
                for (int i = 0; i < _items.Length; i++)
                {
                    bought += _levels[i];
                    total += _items[i].Max;
                }

                return bought / (float)math.max(1, total);
            }
        }

        /// <summary>먼저 사야 하는 항목의 번호. 없으면 -1.</summary>
        int Required(int item)
        {
            ItemKind requires = _items[item].Requires;
            if (requires == ItemKind.None) return -1;
            for (int i = 0; i < _items.Length; i++)
                if (_items[i].Kind == requires) return i;
            return -1;
        }
    }
}
