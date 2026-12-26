using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace CaveEscape
{
    /// <summary>해시 격자로 이웃만 비교하며 겹친 조각을 여러 번 나눠 밀어낸다. 지형 속으로는 밀지 않는다.</summary>
    [BurstCompile]
    struct BoxSeparateJob : IJob
    {
        public int Iterations;
        public float Gap, PushRatio; // Gap은 조각 크기에 대한 최소 간격 비율 (회전한 상자까지 감안)
        public NativeArray<float3> Positions;
        [ReadOnly] public NativeArray<float> Sizes;
        [ReadOnly] public VoxelGrid Grid;

        static int Hash(int3 c) => (c.x * 73856093) ^ (c.y * 19349663) ^ (c.z * 83492791);

        public void Execute()
        {
            int count = Positions.Length;
            if (count < 2) return;

            float maxSize = 0f;
            for (int i = 0; i < count; i++) maxSize = math.max(maxSize, Sizes[i]);
            float cell = math.max(0.05f, maxSize * Gap);

            var delta = new NativeArray<float3>(count, Allocator.Temp);
            for (int iteration = 0; iteration < Iterations; iteration++)
            {
                var map = new NativeParallelMultiHashMap<int, int>(count, Allocator.Temp);
                for (int i = 0; i < count; i++) map.Add(Hash((int3)math.floor(Positions[i] / cell)), i);

                bool moved = false;
                for (int i = 0; i < count; i++)
                {
                    delta[i] = float3.zero;
                }

                for (int i = 0; i < count; i++)
                {
                    int3 home = (int3)math.floor(Positions[i] / cell);
                    for (int z = -1; z <= 1; z++)
                    for (int y = -1; y <= 1; y++)
                    for (int x = -1; x <= 1; x++)
                    {
                        if (!map.TryGetFirstValue(Hash(home + new int3(x, y, z)), out int j, out NativeParallelMultiHashMapIterator<int> it)) continue;
                        do
                        {
                            if (j <= i) continue;

                            float3 apart = Positions[i] - Positions[j];
                            float minDistance = 0.5f * (Sizes[i] + Sizes[j]) * Gap;
                            float distanceSq = math.lengthsq(apart);
                            if (distanceSq >= minDistance * minDistance) continue;

                            float distance = math.sqrt(distanceSq);
                            // 정확히 겹친 쌍은 번호로 정한 방향으로 민다.
                            float3 direction = distance > 1e-4f
                                ? apart / distance
                                : math.normalize(new float3(math.sin(i * 12.9898f), math.cos(j * 78.233f), math.sin(i * 37.719f + j)));

                            float3 push = direction * (minDistance - distance) * 0.5f;
                            delta[i] += push;
                            delta[j] -= push;
                            moved = true;
                        }
                        while (map.TryGetNextValue(out j, ref it));
                    }
                }

                map.Dispose();
                if (!moved) break;

                for (int i = 0; i < count; i++)
                {
                    float3 next = Positions[i] + delta[i] * PushRatio;
                    next.y = math.max(next.y, Sizes[i] * 0.5f + 0.02f);
                    if (Grid.Cells.IsCreated && Grid.IsSolid(Grid.ToCell(next))) continue; // 지형 속으로는 밀지 않는다
                    Positions[i] = next;
                }
            }
        }
    }
}
