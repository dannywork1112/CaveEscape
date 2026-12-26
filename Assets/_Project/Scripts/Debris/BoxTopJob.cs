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
    /// <summary>생성 영역에 쌓인 조각의 가장 높은 위치를 구한다.</summary>
    [BurstCompile]
    [WithAll(typeof(BoxTag))]
    partial struct BoxTopJob : IJobEntity
    {
        public float2 Min, Max;
        public NativeReference<float> Top;

        void Execute(in LocalTransform transform)
        {
            float3 p = transform.Position;
            if (math.all(p.xz >= Min) && math.all(p.xz <= Max)) Top.Value = math.max(Top.Value, p.y);
        }
    }
}
