using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace CaveEscape
{
    /// <summary>빨려 드는 조각을 노즐 쪽으로 옮기며 크기를 줄인다.</summary>
    [BurstCompile]
    [WithOptions(EntityQueryOptions.IgnoreComponentEnabledState)]
    partial struct BoxSuckMoveJob : IJobEntity
    {
        public float3 Nozzle;
        public float ShrinkStart, ShrinkEndScale, ArriveDistance;
        public FixedList128Bytes<float> ShrinkCurve;
        public float Dt, MaxSpeed, Acceleration;

        void Execute(ref LocalTransform transform, ref BoxSucked sucked, EnabledRefRW<BoxDelete> arrived)
        {
            sucked.Speed = math.min(MaxSpeed, sucked.Speed + Acceleration * Dt);

            // 먼 곳에서는 조각마다 다른 길로 들어오고, 입구에 가까워질수록 노즐 한 점으로 모인다.
            float3 toNozzle = Nozzle - transform.Position;
            float fade = math.saturate(math.length(toNozzle) / math.max(0.1f, ShrinkStart * 2f));
            float3 to = toNozzle + sucked.Offset * fade;
            float distance = math.length(to);
            float step = sucked.Speed * Dt;

            bool done = distance <= step + ArriveDistance;
            if (!done)
            {
                transform.Position += to / distance * step;
                // 줄기 시작하는 지점에서 도착 거리까지 진행한 비율을 커브로 바꿔 크기를 정한다.
                // 가까이서 잡힌 조각은 잡힌 거리부터 시작하므로 처음 크기가 1이다.
                float span = math.max(0.05f, math.min(sucked.StartDistance, ShrinkStart) - ArriveDistance);
                float progress = 1f - math.saturate((math.length(toNozzle) - ArriveDistance) / span);
                float x = progress * math.max(0, ShrinkCurve.Length - 1);
                int low = (int)x;
                int high = math.min(low + 1, ShrinkCurve.Length - 1);
                float eased = ShrinkCurve.Length > 0 ? math.lerp(ShrinkCurve[low], ShrinkCurve[high], x - low) : progress;
                float ratio = math.lerp(1f, ShrinkEndScale, eased);
                transform.Scale = sucked.Scale * math.max(ratio, 0.05f); // 입구에 가까울수록 작아진다
            }

            arrived.ValueRW = done;
        }
    }
}
