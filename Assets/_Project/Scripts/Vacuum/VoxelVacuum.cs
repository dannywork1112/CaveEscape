using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;

namespace CaveEscape
{
    /// <summary>청소기 입력. 컨트롤러가 매 프레임 쓴다.</summary>
    public struct VoxelVacuum : IComponentData
    {
        public bool Active;
        public float3 Eye;        // 원뿔 판정의 기준(눈)
        public float3 Direction;
        public float3 BlowDirection; // 내뿜는 방향. 입구에서 조준선 위의 한 점으로 향한다
        public float3 Nozzle;     // 조각이 빨려 들어가는 지점
        public bool PullWhenFull; // 가득 찼어도 계속 끌어당겨 입구에 모을지
        public float HoldRadius;  // 입구에서 이 반지름 안에 들어온 조각은 모여서 머물거나 들어간다
        public float ShrinkStart; // 노즐까지 이 거리(m) 안으로 들어오면 줄기 시작. 가까이서 잡힌 조각은 잡힌 거리부터
        public float ShrinkEndScale; // 노즐에 도착할 때의 크기 비율
        public float ArriveDistance; // 노즐에서 이 거리 안이면 도착으로 보고 없앤다
        public FixedList128Bytes<float> ShrinkCurve; // 줄어드는 모양. 가로: 진행(0 시작, 1 도착), 세로: 줄어든 정도(0 그대로, 1 최종 크기)
        public bool ShowRange;    // 흡입 범위 안의 조각을 찾아 RangePiece 버퍼에 담는다 (표시용)
        public bool Blow;         // 담긴 조각을 입구에서 내뿜는다
        public float BlowRate;    // 초당 내뿜는 조각 수
        public float BlowSpeed;   // 내뿜는 속도 (m/s)
        public float BlowSpread;  // 퍼지는 각도 (라디안, 한쪽)
        public float Range;
        public float CosAngle;
        public float MaxSpeed;
        public float Acceleration;
        public float CaptureRate; // 초당 새로 잡는 조각 수
        public int Capacity;      // 담을 수 있는 조각 수
        public int Stored;        // 지금 담긴 조각 수 (시스템이 쓴다)
        public float Fill;        // 날아오는 조각까지 친 채움 비율 (시스템이 쓴다)
    }
}
