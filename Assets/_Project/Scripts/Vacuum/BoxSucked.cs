using Unity.Entities;
using Unity.Mathematics;

namespace CaveEscape
{
    /// <summary>입구로 들어가는 중인 조각. 충돌체와 물리 속도를 떼고 위치를 직접 옮긴다.</summary>
    public struct BoxSucked : IComponentData
    {
        public float Scale; // 원래 크기
        public float StartDistance; // 잡힌 순간 노즐까지의 거리. 크기 변화의 기준이 된다
        public float3 Offset; // 멀리서 향하는 도착점의 벗어남. 노즐에 가까울수록 0이 된다
        public float Speed;
    }
}
