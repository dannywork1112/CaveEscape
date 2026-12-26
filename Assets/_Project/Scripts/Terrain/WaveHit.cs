using Unity.Entities;
using Unity.Mathematics;

namespace CaveEscape
{
    /// <summary>검기가 지나간 칸 하나. 컨트롤러가 채우고 VoxelSystem이 피해를 주고 비운다.</summary>
    [InternalBufferCapacity(0)]
    public struct WaveHit : IBufferElementData
    {
        public int3 Cell;
        public float Power;     // 벽에 입히는 피해 배율
        public float Strength;  // 타격 강도. 벽이 요구하는 강도보다 낮으면 깨지지 않는다
        public bool NoDebris;   // 조각을 남기지 않고 없앤다
    }
}
