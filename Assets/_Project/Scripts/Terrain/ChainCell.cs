using Unity.Entities;
using Unity.Mathematics;

namespace CaveEscape
{
    /// <summary>연쇄 채굴로 깨기로 한 칸. 컨트롤러가 한 물결씩 채우고 VoxelSystem이 깨고 비운다.</summary>
    [InternalBufferCapacity(0)]
    public struct ChainCell : IBufferElementData
    {
        public int3 Cell;
    }
}
