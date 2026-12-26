using Unity.Entities;
using Unity.Mathematics;

namespace CaveEscape
{
    /// <summary>연쇄 채굴 요청의 공통 값. 칸 목록은 같은 엔티티의 <see cref="ChainCell"/> 버퍼에 있다.</summary>
    public struct VoxelChain : IComponentData
    {
        public float3 Direction; // 조각이 튀는 방향
        public bool Last;        // 마지막 물결이면 처리 뒤에 받침을 확인한다
    }
}
