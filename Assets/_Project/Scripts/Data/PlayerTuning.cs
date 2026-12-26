using UnityEngine;

namespace CaveEscape
{
    /// <summary>플레이어의 몸 크기, 시점, 이동.</summary>
    public sealed class PlayerTuning : ScriptableObject
    {
        [Tooltip("걷기용 상자의 반폭 (m)")]
        public float HalfWidth;
        [Tooltip("걷기용 상자의 높이 (m)")]
        public float Height;
        [Tooltip("눈 높이 (m)")]
        public float EyeHeight;
        [Tooltip("최대 낙하 속도 (m/s)")]
        public float MaxFallSpeed;
        [Tooltip("위아래로 볼 수 있는 각도 (도)")]
        public float PitchLimit;
        [Tooltip("카메라 근접 절단 거리 (m)")]
        public float NearClip;
        [Tooltip("조각과 부딪히는 캡슐의 반지름. 걷기용 상자보다 조금 커야 끼지 않는다")]
        public float BodyRadius;
        [Tooltip("조각과 부딪히는 캡슐의 높이")]
        public float BodyHeight;
        [Tooltip("걷기·달리기 속도, 중력, 마우스 감도")]
        public PlayerMoveSettings Move;
    }
}
