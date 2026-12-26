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
    /// <summary>지운 자리 주변의 굳은 조각에 깨움 표시를 한다.</summary>
    [BurstCompile]
    [WithAll(typeof(BoxFrozen))]
    [WithOptions(EntityQueryOptions.IgnoreComponentEnabledState)]
    partial struct BoxMarkWakeJob : IJobEntity
    {
        public float3 Center;
        public float Radius;

        void Execute(in LocalTransform transform, EnabledRefRW<BoxWake> wake)
        {
            float3 p = transform.Position;
            wake.ValueRW = p.y >= Center.y - 1f && math.distancesq(p.xz, Center.xz) <= Radius * Radius;
        }
    }
}
