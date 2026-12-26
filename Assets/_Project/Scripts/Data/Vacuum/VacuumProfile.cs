using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>청소기 한 종류의 옵션 묶음. 능력치 업그레이드는 이 값에 배율로 곱해진다.</summary>
    [CreateAssetMenu(menuName = "CaveEscape/Vacuum Profile", fileName = "VacuumProfile")]
    public class VacuumProfile : ScriptableObject
    {
        [Header("모양")]
        [Tooltip("손에 든 청소기 프리팹. 원점이 입구 끝이다")]
        public GameObject ViewPrefab;
        [Tooltip("손에 든 청소기의 위치와 조준 표현")]
        public VacuumViewSettings View = new VacuumViewSettings();

        [Header("흡입")] public VacuumSuctionSettings Suction = new VacuumSuctionSettings();
        [Header("탱크")] public VacuumTankSettings Tank = new VacuumTankSettings();
        [Header("줄어듦")] public VacuumShrinkSettings Shrink = new VacuumShrinkSettings();
        [Header("내뿜기")] public VacuumBlowSettings Blow = new VacuumBlowSettings();

        public VacuumValues ToValues()
        {
            return new VacuumValues
            {
                Range = Suction.Range,
                Angle = Suction.Angle,
                Speed = Suction.Speed,
                Acceleration = Suction.Acceleration,
                CaptureRate = Suction.CaptureRate,
                Capacity = Tank.Capacity,
                HoldRadius = Tank.HoldRadius,
                PullWhenFull = Tank.PullWhenFull,
                ShrinkStart = Shrink.StartDistance,
                ShrinkEndScale = Shrink.EndScale,
                ArriveDistance = Shrink.ArriveDistance,
                ShrinkEase = Shrink.Ease,
                BlowRate = Blow.Rate,
                BlowSpeed = Blow.Speed,
                BlowSpread = Blow.Spread,
            };
        }
    }
}
