
namespace CaveEscape
{
    /// <summary>특수 기술들이 함께 쓰는 대상.</summary>
    public sealed class SkillContext
    {
        public readonly IWeaponUpgrades Upgrades;
        public readonly ISkillTerrain Terrain;
        public readonly GameFx Fx;

        public SkillContext(IWeaponUpgrades upgrades, ISkillTerrain terrain, GameFx fx)
        {
            Upgrades = upgrades;
            Terrain = terrain;
            Fx = fx;
        }
    }
}
