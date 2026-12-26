using Unity.Burst;
using Unity.Burst.Intrinsics;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using EcsEntity = Unity.Entities.Entity;

namespace CaveEscape
{
    /// <summary>청소기에 담긴 조각 하나. 내뿜을 때 같은 색, 같은 크기로 다시 만든다.</summary>
    [System.Serializable]
    [InternalBufferCapacity(0)]
    public struct StoredPiece : IBufferElementData
    {
        public float4 Color;
        public float Scale;
    }
}
