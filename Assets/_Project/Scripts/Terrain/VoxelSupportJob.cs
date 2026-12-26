using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace CaveEscape
{
    /// <summary>
    /// 파낸 자리와 닿은 블록에서 출발해 바닥까지 이어졌는지 확인한다.
    /// 아래쪽부터 먼저 따라가므로 대개 몇 칸 만에 끝나고, 바닥에 닿으면 거기서 멈춘다.
    /// 끊긴 덩어리는 끝까지 훑은 뒤 낙하 대기열에 넣는다.
    /// </summary>
    [BurstCompile]
    struct VoxelSupportJob : IJob
    {
        public NativeArray<byte> Grid;
        public int3 Dim;
        [ReadOnly] public NativeArray<int> Removed;
        public NativeQueue<int> FallingCells;

        public void Execute()
        {
            int layer = Dim.x * Dim.z;
            var supported = new NativeHashSet<int>(512, Allocator.Temp); // 받침이 확인된 칸
            var visited = new NativeHashSet<int>(512, Allocator.Temp);   // 이번 탐색에서 지나간 칸
            var stack = new NativeList<int>(512, Allocator.Temp);

            for (int r = 0; r < Removed.Length; r++)
            {
                int i0 = Removed[r];
                var c0 = new int3(i0 % Dim.x, i0 / layer, i0 / Dim.x % Dim.z);
                for (int face = 0; face < 6; face++)
                {
                    int3 n0 = c0 + VoxelFaces.Offset(face);
                    if (math.any(n0 < 0) || math.any(n0 >= Dim)) continue;

                    int seed = n0.x + Dim.x * (n0.z + Dim.z * n0.y);
                    if (Grid[seed] != VoxelCellState.Solid || supported.Contains(seed)) continue; // 비었거나 이미 확인했거나 떨어지는 중

                    visited.Clear();
                    stack.Clear();
                    visited.Add(seed);
                    stack.Add(seed);
                    bool grounded = seed < layer || supported.Contains(seed);

                    while (!grounded && stack.Length > 0)
                    {
                        int i = stack[stack.Length - 1];
                        stack.RemoveAtSwapBack(stack.Length - 1);
                        var c = new int3(i % Dim.x, i / layer, i / Dim.x % Dim.z);

                        // 아래쪽(side 3)을 마지막에 넣어 가장 먼저 꺼내게 한다.
                        for (int t = 0; t < 6 && !grounded; t++)
                        {
                            int side = t == 5 ? 3 : (t < 3 ? t : t + 1);
                            int3 n = c + VoxelFaces.Offset(side);
                            if (math.any(n < 0) || math.any(n >= Dim)) continue;

                            int k = n.x + Dim.x * (n.z + Dim.z * n.y);
                            if (Grid[k] != VoxelCellState.Solid || visited.Contains(k)) continue;

                            if (k < layer || supported.Contains(k))
                            {
                                grounded = true;
                                break;
                            }

                            visited.Add(k);
                            stack.Add(k);
                        }
                    }

                    if (grounded)
                    {
                        // 지나온 칸은 모두 시작 칸과 이어져 있으므로 받침이 있는 것이다.
                        foreach (int v in visited) supported.Add(v);
                    }
                    else
                    {
                        // 끝까지 훑었는데 바닥에 못 닿았다면 이 덩어리 전체가 끊긴 것이다.
                        foreach (int v in visited)
                        {
                            Grid[v] = VoxelCellState.Falling;
                            FallingCells.Enqueue(v);
                        }
                    }
                }
            }
        }
    }
}
