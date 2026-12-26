using Unity.Entities;

namespace CaveEscape
{
    /// <summary>불러온 지형의 칸 하나. 화면 쪽이 채우면 VoxelSystem이 다음 지형 만들기에서 가져가고 비운다.</summary>
    [InternalBufferCapacity(0)]
    public struct SavedTerrainCell : IBufferElementData
    {
        public byte Value;
    }
}
