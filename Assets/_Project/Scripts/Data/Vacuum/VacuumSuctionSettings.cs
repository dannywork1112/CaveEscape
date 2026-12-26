using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>청소기 흡입 설정.</summary>
    [Serializable]
    public class VacuumSuctionSettings
    {
        [Tooltip("흡입 거리 (m). 카메라 눈에서 이 거리 안의 조각만 빨아들인다")]
        [Range(2f, 20f)] public float Range = 7f;
        [Tooltip("흡입 원뿔의 반각 (도). 클수록 넓게 빨아들인다")]
        [Range(5f, 60f)] public float Angle = 10f;
        [Tooltip("조각이 빨려오는 최대 속도 (m/s)")]
        [Range(3f, 40f)] public float Speed = 18f;
        [Range(5f, 100f)] public float Acceleration = 40f;
        [Tooltip("초당 새로 빨아들이는 조각 수")]
        [Range(10, 3000)] public int CaptureRate = 150;
    }
}
