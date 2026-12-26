using UnityEngine;

namespace CaveEscape
{
    /// <summary>흡입, 내뿜기, 겹침 풀기의 동작 수치. 청소기 능력치는 VacuumProfile에 있다.</summary>
    public sealed class VacuumRules : ScriptableObject
    {
        [Tooltip("몰아서 끌어올 수 있는 시간 분량 (초)")]
        public float CaptureBurst;
        [Tooltip("동시에 끌려오는 조각 수 상한의 최소값")]
        public int MinGathered;
        [Tooltip("동시에 끌려오는 상한 = 흡입 속도 x 이 값")]
        public float GatherFactor;
        [Tooltip("가속도에서 속도 추종 강도를 정하는 배율")]
        public float FollowFactor;
        [Tooltip("속도 추종 강도의 범위")]
        public Vector2 FollowRange;
        [Tooltip("입구 반경 근처의 끌어오는 속도 (m/s)")]
        public float PullBaseSpeed;
        [Tooltip("입구에서 멀수록 더하는 속도")]
        public float PullSpeedPerMeter;
        [Tooltip("입구 반경 안에서의 속도 (최대 속도 비율)")]
        public float HoldSpeedRatio;
        [Tooltip("끌려오는 조각의 회전을 줄이는 빠르기")]
        public float PullAngularDamping;
        [Tooltip("입구로 들어가기 시작하는 속도 (m/s)")]
        public float EnterSpeed;
        [Tooltip("벽에 가려졌는지 확인하는 간격 (m)")]
        public float SightStep;
        [Tooltip("조각 앞에서 확인을 멈추는 거리 (m)")]
        public float SightMargin;
        [Tooltip("범위 표시에서 윤곽선을 그리는 최대 조각 수")]
        public int MaxRangeOutlines;
        [Tooltip("몰아서 내뿜을 수 있는 시간 분량 (초)")]
        public float BlowBurst;
        [Tooltip("내뿜는 속도의 무작위 배율")]
        public Vector2 BlowSpeedRange;
        [Tooltip("내뿜는 위치의 흩어짐 (m)")]
        public float BlowJitter;
        [Tooltip("내뿜는 조각의 회전 속도 범위")]
        public Vector2 BlowSpinRange;
        [Tooltip("끌어간 조각 주변을 깨우는 여유 거리 (m)")]
        public float CaptureWakeMargin;
        [Tooltip("버튼을 뗐을 때 남기는 속도 비율")]
        public float LetGoSpeedKeep;
        [Tooltip("한 프레임에 충돌을 다시 켜는 최소 조각 수")]
        public int ReleasePerFrame;
        [Tooltip("모두 풀어 주는 데 걸리는 시간 (초)")]
        public float ReleaseTime;
        [Tooltip("겹친 조각을 밀어내는 반복 횟수")]
        public int SeparateIterations;
        [Tooltip("조각 크기에 대한 최소 간격 비율")]
        public float SeparateGap;
        [Tooltip("한 번에 밀어내는 비율")]
        public float SeparatePush;
    }
}
