using Unity.Entities;
using Unity.Mathematics;

namespace CaveEscape
{
    /// <summary>검기 타격 요청의 공통 값. 칸 목록은 같은 엔티티의 <see cref="WaveHit"/> 버퍼에 있다.</summary>
    public struct VoxelWave : IComponentData
    {
        public float3 Direction; // 조각이 튀는 방향
    }
}
