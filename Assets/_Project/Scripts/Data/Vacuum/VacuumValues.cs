using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>청소기가 한 번에 쓰는 값 전체. 컨트롤러가 이 값을 ECS 청소기 데이터로 옮긴다.</summary>
    public struct VacuumValues
    {
        public float Range, Angle, Speed, Acceleration;
        public int CaptureRate;
        public int Capacity;
        public float HoldRadius;
        public bool PullWhenFull;
        public float ShrinkStart, ShrinkEndScale, ArriveDistance;
        public AnimationCurve ShrinkEase;
        public int BlowRate;
        public float BlowSpeed, BlowSpread;
    }
}
