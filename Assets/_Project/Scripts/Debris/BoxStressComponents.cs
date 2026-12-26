using Unity.Entities;
using Unity.Mathematics;

namespace CaveEscape
{
    /// <summary>서브씬에서 구워지는 고정 설정.</summary>
    public struct BoxSettings : IComponentData
    {
        public Unity.Entities.Entity Prefab;
        public int MaxCount;
        public float RoomHalf;      // 바닥 한 변의 절반 (m)
        public float Spacing;       // 생성 격자 간격 (m)
        public float TimeStep;      // 물리 간격 (초)
        public float RestSpeedSq;
        public float RestSpinSq;
        public float RestDelay;
    }

    /// <summary>입력(MonoBehaviour)이 쓰고 BoxCommandSystem이 읽고 비우는 명령.</summary>
    public struct BoxCommand : IComponentData
    {
        public int SpawnPending;
        public float3 SpawnCenter;
        public int DeleteCount;
        public bool DeleteAll;
        public bool Brush;
        public float3 RayStart;
        public float3 RayEnd;
        public float BrushRadius;
        public bool Freeze;
        public bool WakeAll;
    }

    public struct BoxTag : IComponentData { }

    /// <summary>느린 상태가 이어진 시간.</summary>
    public struct BoxRest : IComponentData { public float Time; }

    /// <summary>PhysicsVelocity를 떼어 정적 충돌체가 된 박스.</summary>
    public struct BoxFrozen : IComponentData { }

    // 아래 셋은 enableable: 병렬 Job이 표시만 하고, 구조 변경은 시스템이 한 번에 한다.
    public struct BoxSettled : IComponentData, IEnableableComponent { }
    public struct BoxDelete : IComponentData, IEnableableComponent { }
    public struct BoxWake : IComponentData, IEnableableComponent { }
}
