using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>능력치가 바꾸는 옵션. 새 옵션은 여기에 추가하고 VacuumController.Boost()로 가져다 쓴다.</summary>
    public enum UpgradeTarget
    {
        AttackRadius,   // 타격 반지름
        AttackDepth,    // 타격 깊이
        AttackPower,    // 조각이 튀는 힘 (Push, Spread, Lift)
        AttackSpeed,    // 타격 속도 (간격을 나눈다)
        VacuumRange,    // 흡입 거리
        VacuumSpeed,    // 조각이 빨려오는 속도
        VacuumCapture,  // 초당 잡는 조각 수
        TankCapacity,   // 탱크 용량
        BlowRate,       // 초당 내뿜는 조각 수
    }
}
