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
    /// <summary>느린 상태가 이어진 시간을 재고, 오래되면 굳힘 표시를 한다.</summary>
    [BurstCompile]
    [WithOptions(EntityQueryOptions.IgnoreComponentEnabledState)]
    partial struct BoxRestJob : IJobEntity
    {
        public float Dt, SpeedSq, SpinSq, Delay;

        void Execute(ref BoxRest rest, in PhysicsVelocity velocity, EnabledRefRW<BoxSettled> settled)
        {
            bool slow = math.lengthsq(velocity.Linear) < SpeedSq && math.lengthsq(velocity.Angular) < SpinSq;
            rest.Time = slow ? rest.Time + Dt : 0f;

            bool ready = rest.Time >= Delay;
            if (ready) rest.Time = 0f; // 다시 깨어났을 때 처음부터 센다
            settled.ValueRW = ready;
        }
    }
}
