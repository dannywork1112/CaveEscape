using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;

namespace CaveEscape
{
    /// <summary>이번 타격의 첫 접촉 정보.</summary>
    public struct VoxelStrike
    {
        public int3 Cell;     // 첫 접촉 블록
        public float3 Point;  // 타격점
        public float3 Normal; // 맞은 면의 방향
        public float FromEye; // 카메라에서 기준 타일까지 시선 방향 거리 (m)
    }
}
