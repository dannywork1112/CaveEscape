using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;

namespace CaveEscape
{
    /// <summary>
    /// 지형 격자. VoxelSystem이 메인 스레드에서만 고치고, 플레이어 이동과 타격점 표시가 읽는다.
    /// </summary>
    public struct VoxelGrid : IComponentData
    {
        public NativeArray<byte> Cells; // 0이면 빈칸
        public int3 Dim;
        public int Shape;
        public int Version;             // 새로 만들 때마다 증가
        public float Cell;              // 블록 한 변 (m)

        const float MinBehindCells = 0.5f;  // 기준 타일에서 카메라 쪽으로 최소한 여는 길이 (칸)
        const float FaceBias = 0.001f;      // 면을 고를 때 비스듬히 본 면도 후보에 남기는 값
        const float MaxRayStep = 0.05f;     // 광선을 따라가는 최대 간격 (m)
        const float RayStepCells = 0.25f;   // 광선을 따라가는 간격 (칸)

        public float3 Origin => new float3(-Dim.x * 0.5f, 0f, -Dim.z * 0.5f) * Cell;

        public int3 ToCell(float3 world) => (int3)math.floor((world - Origin) / Cell);
        public float3 CenterOf(int3 c) => Origin + ((float3)c + 0.5f) * Cell;

        public bool IsSolid(int3 c) =>
            math.all(c >= 0) && math.all(c < Dim) && Cells[c.x + Dim.x * (c.z + Dim.z * c.y)] != 0;

        /// <summary>조준점이 향한 타일, 곧 십자선(가운데 광선)이 Range 안에서 처음 닿는 블록이 이번 타격의 기준이다.</summary>
        public bool TryStrike(float3 origin, float3 direction, float range, out VoxelStrike strike)
        {
            strike = default;
            if (!Raycast(origin, direction, range, out float3 point, out int3 cell, out float3 normal)) return false;

            strike = new VoxelStrike
            {
                Cell = cell,
                Point = point,
                Normal = normal,
                FromEye = math.max(0f, math.dot(point - origin, direction)),
            };
            return true;
        }

        /// <summary>기준 타일에서 카메라 쪽으로 열려 있는 길이. 카메라 뒤까지는 가지 않고, 최소 반 칸은 둔다.</summary>
        float Behind(in VoxelStrike strike, float front) => math.max(Cell * MinBehindCells, math.min(front, strike.FromEye));

        /// <summary>
        /// 타격에 부서지는 블록인가. 반지름 radius의 통 안에 있으면 부서진다.
        /// 통은 기준 타일에서 카메라 쪽으로 front만큼 열려 있고, 시선 방향으로는 곧게 가다가
        /// 끝 radius만큼은 반구로 둥글게 닫혀서 기준 타일에서 depth 지점에서 끝난다.
        /// 기준 타일은 크기와 상관없이 항상 부서져서 최소 한 칸은 깎인다.
        /// 타격 처리와 아웃라인 표시가 같은 기준을 쓴다.
        /// </summary>
        public bool InStrike(int3 c, in VoxelStrike strike, float3 direction, float radius, float depth, float front)
        {
            if (!IsSolid(c)) return false;
            if (math.all(c == strike.Cell)) return true;

            float3 offset = CenterOf(c) - strike.Point;
            float along = math.dot(offset, direction);
            if (along < -Behind(strike, front) || along > depth) return false;

            float straight = math.max(0f, depth - radius);        // 곧은 부분의 길이
            float axial = along < 0f ? along : math.min(along, straight);
            return math.lengthsq(offset - direction * axial) <= radius * radius;
        }

        /// <summary>
        /// 개수로 깨는 타격의 대상. 때린 면을 따라 층마다, 조준점에 가까운 블록부터 count개씩 고른다. 첫 층에는 기준 타일이 항상 들어간다.
        /// </summary>
        public void StrikeBlocks(in VoxelStrike strike, float3 direction, int count, int layers, NativeList<int3> result)
        {
            float3 weight = math.abs(strike.Normal) * (math.abs(direction) + FaceBias); // 모서리를 맞히면 더 정면으로 보는 면을 고른다
            if (math.csum(weight) <= 0f) weight = math.abs(direction);
            int axis = weight.x >= weight.y && weight.x >= weight.z ? 0 : weight.y >= weight.z ? 1 : 2;
            int u = (axis + 1) % 3, v = (axis + 2) % 3;
            int inward = direction[axis] >= 0f ? 1 : -1;
            int window = (int)math.ceil(math.sqrt((float)count));

            var cells = new NativeList<int3>(Allocator.Temp);
            var distances = new NativeList<float>(Allocator.Temp);
            for (int k = 0; k < math.max(1, layers); k++)
            {
                cells.Clear();
                distances.Clear();
                for (int a = -window; a <= window; a++)
                for (int b = -window; b <= window; b++)
                {
                    int3 c = strike.Cell;
                    c[axis] += inward * k;
                    c[u] += a;
                    c[v] += b;
                    if (!IsSolid(c)) continue;
                    float3 offset = CenterOf(c) - strike.Point;
                    float distance = offset[u] * offset[u] + offset[v] * offset[v];
                    if (k == 0 && a == 0 && b == 0) distance = -1f;
                    cells.Add(c);
                    distances.Add(distance);
                }

                for (int n = 0; n < count; n++)
                {
                    int best = -1;
                    for (int i = 0; i < cells.Length; i++)
                        if (distances[i] < float.MaxValue && (best < 0 || distances[i] < distances[best])) best = i;
                    if (best < 0) break;
                    result.Add(cells[best]);
                    distances[best] = float.MaxValue;
                }
            }
        }

        /// <summary>통을 감싸는 칸 범위. 이 안만 훑으면 된다.</summary>
        public void StrikeBounds(in VoxelStrike strike, float3 direction, float radius, float depth, float front, out int3 min, out int3 max)
        {
            float3 a = strike.Point - direction * Behind(strike, front);
            float3 b = strike.Point + direction * depth;
            float3 extent = radius * math.sqrt(math.saturate(1f - direction * direction));
            min = math.max(ToCell(math.min(a, b) - extent), 0);
            max = math.min(ToCell(math.max(a, b) + extent), Dim - 1);
        }

        /// <summary>광선이 처음 만나는 블록. normal은 맞은 면의 방향.</summary>
        public bool Raycast(float3 origin, float3 direction, float range, out float3 point, out int3 cell, out float3 normal)
        {
            int3 previous = ToCell(origin);
            float step = math.min(MaxRayStep, Cell * RayStepCells);
            for (float t = 0f; t <= range; t += step)
            {
                point = origin + direction * t;
                cell = ToCell(point);
                if (IsSolid(cell))
                {
                    normal = math.normalizesafe((float3)(previous - cell), -direction);
                    return true;
                }

                if (point.y < 0f) break;
                previous = cell;
            }

            point = default;
            cell = default;
            normal = default;
            return false;
        }
    }
}
