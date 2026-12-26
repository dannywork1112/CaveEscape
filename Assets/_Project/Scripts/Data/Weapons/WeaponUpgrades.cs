using System.Collections.Generic;
using Unity.Mathematics;

namespace CaveEscape
{
    /// <summary>
    /// 무기 강화 항목의 해석 규칙. 항목과 수치는 <see cref="WeaponUpgradeTable"/> 에셋에,
    /// 산 단계는 <see cref="WeaponGrowth"/>에 있다.
    /// </summary>
    public static class WeaponUpgrades
    {
        static WeaponUpgradeTable Table => GameData.Weapons;
        public static WeaponItem[] Items => Table.Items;

        /// <summary>씬에 지정한 무기 뒤에, 강화 표에만 있는 무기를 이어 붙인다. 새 무기는 표에 넣으면 게임에 나온다.</summary>
        public static WeaponProfile[] Roster(WeaponProfile[] assigned)
        {
            var list = new List<WeaponProfile>(assigned ?? new WeaponProfile[0]);
            foreach (WeaponStrength strength in Table.Weapons)
                if (strength.Weapon != null && !list.Contains(strength.Weapon)) list.Add(strength.Weapon);
            return list.ToArray();
        }

        /// <summary>항목의 level단계 효과를 결과에 적는다.</summary>
        public static void Apply(ref WeaponBonus b, WeaponItem item, int level)
        {
            float added = item.PerLevel * level;
            float value = item.BaseValue + added;
            switch (item.Kind)
            {
                case ItemKind.Speed: b.SpeedBoost = added; break;
                case ItemKind.Blocks: b.Blocks = (int)math.round(added); break;
                case ItemKind.Layers: b.Layers = (int)math.round(added); break;
                case ItemKind.RageNeed: b.ComboLess = (int)math.round(-added); break;
                case ItemKind.RageTime: b.RageTime = added; break;
                case ItemKind.Range: b.Range = added; break;
                case ItemKind.ChargeMove: b.ChargeMove = value; break;
                case ItemKind.ChargeTime: b.ChargeLess = -added; break;
                case ItemKind.ChainUnlock: b.Chain = level > 0; break;
                case ItemKind.RageUnlock: b.Rage = level > 0; break;
                case ItemKind.StrongUnlock: b.Strong = level > 0; break;
                case ItemKind.SuperUnlock: b.Super = level > 0; break;
                case ItemKind.ChainMax: b.ChainMax = (int)math.round(value); break;
                case ItemKind.ChainCooldown: b.ChainCooldown = value; break;
                case ItemKind.ChainDuration: b.ChainDuration = value; break;
                case ItemKind.WaveCount: b.WaveCount = (int)math.round(added); break;
                case ItemKind.WaveTime: b.WaveTime = added; break;
            }
        }

        /// <summary>이 항목이 level단계일 때의 수치 설명. 기본 수치는 무기 에셋에서 읽는다.</summary>
        public static string Value(WeaponItem item, int level, WeaponProfile weapon)
        {
            if (item.IsUnlock) return level > 0 ? StringTable.Get(TextKey.UpgradeUnlockedText) : StringTable.Get(TextKey.UpgradeLockedText);
            return string.Format(item.Format, BaseValue(item, weapon) + item.PerLevel * level);
        }

        static float BaseValue(WeaponItem item, WeaponProfile weapon)
        {
            if (weapon == null || weapon.Basic == null) return item.BaseValue;
            switch (item.Kind)
            {
                case ItemKind.Blocks: return weapon.Basic.ToValues().Blocks;
                case ItemKind.Layers: return weapon.Basic.ToValues().Layers;
                default: return weapon.Special != null ? weapon.Special.BaseValue(item.Kind, item.BaseValue) : item.BaseValue;
            }
        }

        /// <summary>clue번째 단서가 해금하는 강화의 이름들. 없으면 빈 문자열.</summary>
        public static string OpenedAt(int clue)
        {
            var names = new List<string>();
            foreach (WeaponItem item in Items)
                if (item.Clue > 0 && item.Clue == clue && item.Weapon != null) names.Add($"{item.Weapon.DisplayName} {item.Name}");
            return string.Join(", ", names);
        }
    }
}
