using UnityEngine;

namespace CaveEscape
{
    /// <summary>손에 든 도구(해머, 곡괭이, 주먹)의 모델과 휘두르는 동작.</summary>
    public sealed class ToolLook : ScriptableObject
    {
        [Tooltip("도구를 든 손 위치 (카메라 기준)")]
        public Vector3 ToolPosition;
        [Tooltip("도구 옆 기울기 (도)")]
        public float ToolRoll;
        [Tooltip("들고 있을 때 각도")]
        public float RestPitch;
        [Tooltip("내려칠 때 각도")]
        public float StrikePitch;
        [Tooltip("충전이 끝났을 때 치켜드는 각도")]
        public float ChargeRaise;
        [Tooltip("치켜드는 빠르기 (1이면 충전과 같은 속도)")]
        public float ChargeRaiseSpeed;
        [Tooltip("충전 끝에 떨리는 폭")]
        public float ChargeShake;
        [Tooltip("떨기 시작하는 충전 비율")]
        public float ChargeShakeStart;
        [Tooltip("한 손의 부품")]
        public ModelPart[] Fist;
        [Tooltip("오른손, 왼손의 대기 위치")]
        public Vector3[] FistRest;
        [Tooltip("주먹이 향하는 점까지의 거리 (m)")]
        public float FistAimDistance;
        [Tooltip("때릴 때 뻗는 거리 (m)")]
        public float FistReach;
        [Tooltip("타격 간격 중 도구를 휘두르는 비율")]
        public float ToolSwingRatio;
        [Tooltip("도구 휘두르는 시간 (최소, 최대)")]
        public Vector2 ToolSwingTime;
        [Tooltip("타격 간격 중 주먹을 뻗는 비율")]
        public float FistSwingRatio;
        [Tooltip("주먹 뻗는 시간 (최소, 최대)")]
        public Vector2 FistSwingTime;
        [Tooltip("휘두름 중 내려치는 구간의 비율")]
        public float DownPhase;
    }
}
