using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Physics.Systems;
using Unity.Rendering;
using Unity.Transforms;
using EcsEntity = Unity.Entities.Entity;

namespace CaveEscape
{
    /// <summary>붓 반경 안의 조각에 삭제 표시를 한다.</summary>
    [BurstCompile]
    [WithAll(typeof(BoxTag))]
    [WithOptions(EntityQueryOptions.IgnoreComponentEnabledState)]
    partial struct BoxMarkDeleteJob : IJobEntity
    {
        public float3 Center;
        public float RadiusSq;

        void Execute(in LocalTransform transform, EnabledRefRW<BoxDelete> delete)
        {
            delete.ValueRW = math.distancesq(transform.Position, Center) <= RadiusSq;
        }
    }
}
