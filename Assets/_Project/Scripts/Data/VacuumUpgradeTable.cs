using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 청소기 업그레이드 데이터. 능력치마다 이름이 있는 칸을 두고, 능력치마다 단서별 상한을 가진다.
    /// </summary>
    [CreateAssetMenu(menuName = "CaveEscape/Vacuum Upgrade Table", fileName = "VacuumUpgradeTable")]
    public sealed class VacuumUpgradeTable : ScriptableObject
    {
        [Tooltip("흡입 거리")]
        public VacuumStat SuctionRange;
        [Tooltip("흡입 속도 (빨려오는 속도와 초당 잡는 수)")]
        public VacuumStat SuctionSpeed;
        [Tooltip("탱크 용량")]
        public VacuumStat TankCapacity;

        /// <summary>화면에 보이는 순서의 능력치 목록.</summary>
        public UpgradeStat[] Stats => new[] { SuctionRange, SuctionSpeed, TankCapacity };
    }
}
