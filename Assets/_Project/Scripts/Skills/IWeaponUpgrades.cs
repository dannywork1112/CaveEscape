
namespace CaveEscape
{
    /// <summary>특수 기술이 읽는 강화 결과. 구매와 레벨 변경은 <see cref="UpgradeShop"/>을 거친다.</summary>
    public interface IWeaponUpgrades
    {
        /// <summary>무기에 적용된 지금의 강화 효과.</summary>
        WeaponBonus Bonus(WeaponProfile weapon);
        /// <summary>분노에 필요한 연속 공격 횟수.</summary>
        int ComboNeed(RageData rule, WeaponProfile weapon);
    }
}
