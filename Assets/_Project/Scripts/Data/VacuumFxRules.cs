using UnityEngine;

namespace CaveEscape
{
    /// <summary>청소기 소리와 입자.</summary>
    public sealed class VacuumFxRules : ScriptableObject
    {
        [Tooltip("흡입 음량 (기본, 적재 비례)")]
        public Vector2 SuckVolume;
        [Tooltip("음량이 바뀌는 빠르기")]
        public float SuckFadeSpeed;
        [Tooltip("음높이 (기본, 적재 비례)")]
        public Vector2 SuckPitch;
        [Tooltip("가득 찼을 때 음높이 추가")]
        public float FullPitchBonus;
        [Tooltip("음높이 따라가는 빠르기")]
        public float PitchFollow;
        [Tooltip("이 음량 아래면 정지")]
        public float StopBelow;
        [Tooltip("내뿜기 음량")]
        public float BlowVolume;
        [Tooltip("내뿜기 음량 빠르기")]
        public float BlowFadeSpeed;
        [Tooltip("한 번에 낼 톡 소리 최대")]
        public int PopPerFrame;
        [Tooltip("톡 음량")]
        public float PopVolume;
        [Tooltip("톡 음높이 범위")]
        public Vector2 PopPitch;
        [Tooltip("톡 간격")]
        public float PopInterval;
        [Tooltip("흡입 연기 (크기, 수명)")]
        public Vector2 PopPuff;
        [Tooltip("흡입 연기 색")]
        public Color PopPuffColor;
        [Tooltip("흡입 연기 수")]
        public int PopPuffCount;
        [Tooltip("가득 경고 음량")]
        public float FullVolume;
        [Tooltip("가득 경고 간격")]
        public float FullInterval;
        [Tooltip("흡입 줄기 (초당)")]
        public float StreamRate;
        [Tooltip("가득 찼을 때 (초당)")]
        public float StreamFullRate;
        [Tooltip("줄기 최대 거리")]
        public float StreamMaxDistance;
        [Tooltip("줄기 시작 최소 거리")]
        public float StreamStart;
        [Tooltip("먼 쪽 거리 하한")]
        public float StreamMinFar;
        [Tooltip("원뿔 각도 상한")]
        public float StreamMaxAngle;
        [Tooltip("원뿔 안 퍼짐")]
        public Vector2 StreamSpread;
        [Tooltip("속도")]
        public Vector2 StreamSpeed;
        [Tooltip("최소 수명")]
        public float StreamMinLife;
        [Tooltip("크기")]
        public Vector2 StreamSize;
        [Tooltip("줄기 색")]
        public Color StreamColor;
        [Tooltip("가득 찼을 때 색")]
        public Color StreamFullColor;
        [Tooltip("내뿜는 연기 (초당)")]
        public float BlowRate;
        [Tooltip("방향 흩어짐")]
        public float BlowScatter;
        [Tooltip("속도")]
        public Vector2 BlowSpeed;
        [Tooltip("연기 (크기, 수명)")]
        public Vector2 BlowPuff;
        [Tooltip("연기 색")]
        public Color BlowColor;
    }
}
