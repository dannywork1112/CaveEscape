using UnityEngine;

namespace CaveEscape
{
    /// <summary>화면 번쩍임, 흔들림, 렌즈, 타격 조명, 화면 덮개.</summary>
    public sealed class ScreenFxRules : ScriptableObject
    {
        [Tooltip("초강타가 터질 때")]
        public ScreenImpulse BigBurst;
        [Tooltip("분노 시작")]
        public ScreenImpulse RageStart;
        [Tooltip("분노 취소")]
        public ScreenImpulse RageCancel;
        [Tooltip("분노 종료")]
        public ScreenImpulse RageEnd;
        [Tooltip("충전 1단계")]
        public ScreenImpulse ChargeStrong;
        [Tooltip("충전 2단계")]
        public ScreenImpulse ChargeSuper;
        [Tooltip("충전 강타 발동")]
        public ScreenImpulse ReleaseStrong;
        [Tooltip("튕길 때 조명색")]
        public Color BlockedLightColor;
        [Tooltip("표면에서 띄우는 거리")]
        public float HitLightOffset;
        [Tooltip("조명 범위 (기본, 조각 수 비례, 강타)")]
        public Vector3 HitLightRange;
        [Tooltip("조명 세기 (기본, 조각 수 비례, 강타)")]
        public Vector3 HitLightPeak;
        [Tooltip("튕길 때 추가 세기")]
        public float BlockedPeakBonus;
        [Tooltip("조명이 꺼지는 빠르기")]
        public float HitLightDecay;
        [Tooltip("이 세기 아래면 끔")]
        public float HitLightOffBelow;
        [Tooltip("흔들림이 잦아드는 빠르기")]
        public float TraumaDecay;
        [Tooltip("흔들림 곡선 지수")]
        public float TraumaPower;
        [Tooltip("흔들림 빠르기")]
        public float ShakeFrequency;
        [Tooltip("위치 흔들림 폭")]
        public float ShakeDistance;
        [Tooltip("회전 흔들림 폭 (도)")]
        public Vector3 ShakeAngles;
        [Tooltip("반동 세기")]
        public float KickPitch;
        [Tooltip("반동 기울기")]
        public float KickRoll;
        [Tooltip("반동 복원력")]
        public float KickSpring;
        [Tooltip("반동 감쇠")]
        public float KickDamping;
        [Tooltip("반동 각도 한계")]
        public float KickLimit;
        [Tooltip("반동 속도 한계")]
        public float KickSpeedLimit;
        [Tooltip("울림 중 최소 흔들림")]
        public float RumbleTrauma;
        [Tooltip("시야 튐이 줄어드는 빠르기")]
        public float FovDecay;
        [Tooltip("왜곡이 줄어드는 빠르기")]
        public float LensDecay;
        [Tooltip("색 번짐이 줄어드는 빠르기")]
        public float ChromaDecay;
        [Tooltip("충전 중 오목 왜곡")]
        public float ChargeLens;
        [Tooltip("왜곡 한계")]
        public float LensLimit;
        [Tooltip("색 번짐 한계")]
        public float ChromaLimit;
        [Tooltip("시야 변화 범위")]
        public Vector2 FovOffsetRange;
        [Tooltip("최종 시야각 범위")]
        public Vector2 FovRange;
        [Tooltip("번쩍임이 사라지는 빠르기")]
        public float FlashDecay;
        [Tooltip("충격파 고리 시간")]
        public float RingTime;
        [Tooltip("고리 크기 (화면 높이 배수)")]
        public Vector2 RingScale;
        [Tooltip("고리 진하기")]
        public float RingAlpha;
        [Tooltip("고리가 옅어지는 지수")]
        public float RingFade;
        [Tooltip("속도선 회전 간격")]
        public float SpeedLineInterval;
        [Tooltip("두 겹 사이 각도")]
        public float SpeedLineAngle;
        [Tooltip("속도선 크기")]
        public float SpeedLineScale;
        [Tooltip("바깥 겹 추가 크기")]
        public float SpeedLineLayerScale;
        [Tooltip("크기 출렁임")]
        public float SpeedLineWobble;
        [Tooltip("출렁임 빠르기")]
        public float SpeedLineWobbleSpeed;
        [Tooltip("진하기 (안쪽, 바깥)")]
        public Vector2 SpeedLineAlpha;
        [Tooltip("충전 테두리 깜빡임의 기준 밝기")]
        public float PulseBase;
        [Tooltip("충전 테두리 깜빡임의 폭")]
        public float PulseSwing;
        [Tooltip("충격파 고리가 퍼지며 느려지는 지수")]
        public float RingEasePower;
        [Tooltip("타격 연출 후처리 볼륨의 우선순위")]
        public float VolumePriority;

        [Header("지속 분위기")]
        [Tooltip("충전 중")]
        public MoodLook ChargeMood;
        [Tooltip("분노 중")]
        public MoodLook FlurryMood;

        [Header("충전 테두리")]
        [Tooltip("강타 구간")]
        public TintLook StrongTint;
        [Tooltip("초강타 구간")]
        public TintLook SuperTint;
    }
}
