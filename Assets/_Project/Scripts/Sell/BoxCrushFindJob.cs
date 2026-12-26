using Unity.Burst;
using Unity.Burst.Intrinsics;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using EcsEntity = Unity.Entities.Entity;

namespace CaveEscape
{
    /// <summary>분쇄기 입구 안에 있는 조각을 찾는다. 이미 빨리거나 갈리는 중인 조각은 질의에서 뺀다.</summary>
    /// <summary>IJobEntity는 Entity 매개변수를 별칭으로 처리하지 못해서 청크 잡으로 쓴다.</summary>
    [BurstCompile]
    struct BoxCrushFindJob : IJobChunk
    {
        [ReadOnly] public NativeArray<float3> Centers;
        [ReadOnly] public EntityTypeHandle EntityType;
        [ReadOnly] public ComponentTypeHandle<LocalTransform> TransformType;
        public NativeQueue<EcsEntity>.ParallelWriter Found;
        public float HalfX, HalfZ, Top;

        public void Execute(in ArchetypeChunk chunk, int unfilteredChunkIndex, bool useEnabledMask, in v128 chunkEnabledMask)
        {
            NativeArray<EcsEntity> entities = chunk.GetNativeArray(EntityType);
            NativeArray<LocalTransform> transforms = chunk.GetNativeArray(ref TransformType);
            for (int i = 0; i < chunk.Count; i++)
            {
                float3 position = transforms[i].Position;
                for (int c = 0; c < Centers.Length; c++)
                {
                    float3 offset = position - Centers[c];
                    if (math.abs(offset.x) <= HalfX && math.abs(offset.z) <= HalfZ && position.y <= Centers[c].y + Top)
                    {
                        Found.Enqueue(entities[i]);
                        break;
                    }
                }
            }
        }
    }
}
