using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>내뿜기 설정.</summary>
    [Serializable]
    public class VacuumBlowSettings
    {
        [Tooltip("기본 탱크 용량일 때 초당 내뿜는 조각 수. 탱크가 커지면 같은 비율로 늘어난다")]
        [Range(20, 1500)] public int Rate = 250;
        [Tooltip("조각이 나가는 속도 (m/s)")]
        [Range(3f, 40f)] public float Speed = 14f;
        [Tooltip("조각이 퍼지는 각도 (한쪽, 도)")]
        [Range(0f, 30f)] public float Spread = 8f;
    }
}
