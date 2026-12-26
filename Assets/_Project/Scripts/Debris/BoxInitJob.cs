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
    /// <summary>새로 만든 조각의 위치, 속도, 색을 정한다.</summary>
    [BurstCompile]
    struct BoxInitJob : IJobParallelFor
    {
        [ReadOnly] public NativeArray<EcsEntity> Created;
        [NativeDisableParallelForRestriction] public ComponentLookup<LocalTransform> Transforms;
        [NativeDisableParallelForRestriction] public ComponentLookup<PhysicsVelocity> Velocities;
        [NativeDisableParallelForRestriction] public ComponentLookup<URPMaterialPropertyBaseColor> Colors;

        public int Side;
        public float Spacing, Scale;
        public float3 Origin;
        public uint Seed;

        public void Execute(int i)
        {
            EcsEntity e = Created[i];
            var random = Random.CreateFromIndex(Seed + (uint)i);
            float3 position = Origin + new float3((i % Side + 0.5f) * Spacing, 0f, (i / Side + 0.5f) * Spacing);
            Transforms[e] = LocalTransform.FromPositionRotationScale(position, quaternion.identity, Scale);
            Velocities[e] = new PhysicsVelocity { Linear = new float3(0f, -5f, 0f) };
            // 벽돌 색은 텍스처가 맡고, 박스마다 밝기만 조금씩 다르게 한다.
            float shade = random.NextFloat(0.8f, 1.1f);
            Colors[e] = new URPMaterialPropertyBaseColor { Value = new float4(shade, shade, shade, 1f) };
        }
    }
}
