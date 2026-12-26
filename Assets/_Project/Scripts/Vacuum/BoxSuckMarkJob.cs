using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace CaveEscape
{
    /// <summary>흡입 범위에 든 조각에 표시를 켠다.</summary>
    [BurstCompile]
    [WithAll(typeof(BoxTag))]
    [WithNone(typeof(BoxSucked), typeof(BoxSold), typeof(BoxPulled))]
    [WithOptions(EntityQueryOptions.IgnoreComponentEnabledState)]
    partial struct BoxSuckMarkJob : IJobEntity
    {
        public VoxelVacuum Vacuum;
        [ReadOnly] public VoxelGrid Grid;
        public float SightStep, SightMargin;

        void Execute(in LocalTransform transform, EnabledRefRW<BoxDelete> mark)
        {
            float3 to = transform.Position - Vacuum.Eye;
            float distance = math.length(to);
            bool inside = distance <= Vacuum.Range && distance > 0.01f &&
                          math.dot(to / distance, Vacuum.Direction) >= Vacuum.CosAngle;

            if (inside)
            {
                // 벽 너머의 조각은 빨지 않는다.
                float3 direction = to / distance;
                for (float t = SightStep; t < distance - SightMargin; t += SightStep)
                {
                    if (!Grid.IsSolid(Grid.ToCell(Vacuum.Eye + direction * t))) continue;
                    inside = false;
                    break;
                }
            }

            mark.ValueRW = inside;
        }
    }
}
