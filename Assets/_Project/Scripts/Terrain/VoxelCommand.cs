using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;

namespace CaveEscape
{
    /// <summary>입력이 쓰고 VoxelSystem이 읽고 비우는 명령.</summary>
    public struct VoxelCommand : IComponentData
    {
        public bool Hit;
        public float3 RayOrigin;
        public float3 RayDirection;
        public float Range;      // 타격이 닿는 거리 (m)
        public float Radius;     // 타격 원통의 반지름 (m)
        public float Depth;      // 기준 타일에서 시선 방향으로 파고드는 깊이 (m)
        public float Front;      // 기준 타일에서 카메라 쪽으로 열려 있는 길이 (m)
        public int Blocks;       // 0보다 크면 반지름·깊이 대신 개수로 깬다: 한 층의 블록 개수
        public int Layers;       // 때린 면에서 안쪽으로 파고드는 층 수
        public int Split;        // 부서진 블록 한 변을 몇 조각으로 나눌지 (2면 8조각)
        public float Push;       // 조각이 튀어나오는 속도
        public float Spread;     // 조각이 좌우로 퍼지는 속도
        public float Lift;       // 위로 띄우는 속도
        public float2 SpeedRange; // 조각마다 속도에 곱하는 배율의 최소, 최대
        public float2 Spin;       // 조각마다 주는 회전 속도(rad/s)의 최소, 최대
        public float SurfaceBias; // 0이면 타격점에서 사방으로, 1이면 맞은 면 바깥으로
        public bool Collapse;    // 땅에서 끊긴 부분 무너뜨리기
        public float Power;      // 타격 위력 배율(1=기본). 단단한 벽일수록 한 번에 입히는 피해가 줄어 여러 번 때려야 깨진다. 0 이하면 1로 본다
        public float Strength;   // 타격 강도. 벽마다 필요한 강도(동굴의 단단한 벽)보다 낮으면 깨지지 않는다
        public bool NoDrop;      // 켜면 부서진 블록이 조각을 남기지 않는다 (디버그)
        public int Rebuild;      // TerrainShape 값
        public float CellSize;   // 지형 블록 한 변 (m). 다시 만들 때 적용된다
    }
}
