using Unity.Burst;
using Unity.Burst.Intrinsics;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using EcsEntity = Unity.Entities.Entity;

namespace CaveEscape
{
    /// <summary>팔린 조각을 날려 보내고, 시간이 다 되면 삭제 표시를 켠다.</summary>
    [BurstCompile]
    [WithOptions(EntityQueryOptions.IgnoreComponentEnabledState)]
    partial struct BoxSoldJob : IJobEntity
    {
        public float Dt, ArcHeight, SpinSpeed, ShrinkSpeed;

        void Execute(ref LocalTransform transform, ref BoxSold sold, EnabledRefRW<BoxDelete> expired)
        {
            sold.Age += Dt;
            float t = math.saturate(sold.Age / sold.Duration);

            // 입구 위에서 빙글 돌며 점점 빠르게 분쇄기 아래로 떨어진다.
            float3 position = math.lerp(sold.Start, sold.End, t);
            position.y = math.lerp(sold.Start.y, sold.End.y, t * t) + ArcHeight * math.sin(math.PI * t);
            transform.Position = position;
            transform.Rotation = math.mul(quaternion.RotateY(Dt * SpinSpeed), transform.Rotation);
            transform.Scale = math.lerp(sold.ScaleFrom, sold.ScaleTo, math.saturate(t * ShrinkSpeed));

            expired.ValueRW = t >= 1f;
        }
    }
}
