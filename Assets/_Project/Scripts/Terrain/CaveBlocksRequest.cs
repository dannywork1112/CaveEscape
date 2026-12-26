using Unity.Entities;
using UnityEngine;
using EcsEntity = Unity.Entities.Entity;

namespace CaveEscape
{
    /// <summary>구울 때만 있는 요청. 구운 결과에는 남지 않는다.</summary>
    [TemporaryBakingType]
    public struct CaveBlocksRequest : IComponentData
    {
        public EcsEntity Prefab;
    }
}
