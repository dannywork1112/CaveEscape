using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace CaveEscape
{
    /// <summary>흡입 범위 안의 조각을 찾는다. BoxSuckMarkJob과 같은 판정이고, 이미 끌려오는 조각도 포함한다.</summary>
    [BurstCompile]
    [WithAll(typeof(BoxTag))]
    [WithNone(typeof(BoxSucked), typeof(BoxSold))]
    partial struct BoxRangeFindJob : IJobEntity
    {
        public VoxelVacuum Vacuum;
        [ReadOnly] public VoxelGrid Grid;
        public NativeQueue<RangePiece>.ParallelWriter Found;
        public float SightStep, SightMargin;

        void Execute(in LocalTransform transform)
        {
            float3 to = transform.Position - Vacuum.Eye;
            float distance = math.length(to);
            if (distance > Vacuum.Range || distance <= 0.01f) return;
            if (math.dot(to / distance, Vacuum.Direction) < Vacuum.CosAngle) return;

            float3 direction = to / distance;
            for (float t = SightStep; t < distance - SightMargin; t += SightStep)
                if (Grid.IsSolid(Grid.ToCell(Vacuum.Eye + direction * t))) return; // 벽 너머는 뺀다

            Found.Enqueue(new RangePiece
            {
                Position = transform.Position,
                Scale = transform.Scale,
                Rotation = transform.Rotation,
                Distance = distance,
            });
        }
    }
}
