using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;

namespace CaveEscape
{
    /// <summary>끌려오는 조각의 속도를 입구 쪽으로 맞춘다. 중력은 상쇄하고, 입구 가까이서는 약하게만 당긴다.</summary>
    [BurstCompile]
    [WithAll(typeof(BoxPulled))]
    partial struct BoxPullJob : IJobEntity
    {
        public float3 Nozzle, Gravity;
        public float Dt, Speed, Hold, Follow;
        public float BaseSpeed, SpeedPerMeter, HoldSpeedRatio, AngularDamping;

        void Execute(in LocalTransform transform, ref PhysicsVelocity velocity, ref BoxRest rest)
        {
            rest.Time = 0f; // 느려져도 굳히지 않는다

            float3 to = Nozzle - transform.Position;
            float distance = math.length(to);
            float3 direction = to / math.max(distance, 0.001f);

            // 입구 반경 밖에서는 가까워질수록 느려지고, 안에서는 살살 당겨 느슨한 덩어리를 만든다.
            float speed = distance > Hold
                ? math.min(Speed, BaseSpeed + (distance - Hold) * SpeedPerMeter)
                : math.min(BaseSpeed, Speed * HoldSpeedRatio) * math.saturate(distance / Hold);

            float3 wanted = direction * speed - Gravity / Follow; // 중력만큼 위로 밀어 떠 있게 한다
            velocity.Linear = math.lerp(velocity.Linear, wanted, math.saturate(Follow * Dt));
            velocity.Angular *= math.saturate(1f - AngularDamping * Dt);
        }
    }
}
