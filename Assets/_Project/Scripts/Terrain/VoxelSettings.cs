using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;

namespace CaveEscape
{
    /// <summary>지형 생성에 쓰는 프리팹 설정 싱글톤.</summary>
    public struct VoxelSettings : IComponentData
    {
        public Unity.Entities.Entity BlockPrefab;
    }
}
