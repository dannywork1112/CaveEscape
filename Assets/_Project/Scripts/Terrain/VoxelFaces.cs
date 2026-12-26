using Unity.Mathematics;

namespace CaveEscape
{
    /// <summary>블록의 여섯 면.</summary>
    public static class VoxelFaces
    {
        /// <summary>side(0~5)번 면 바깥의 이웃 칸 방향. +x, -x, +y, -y, +z, -z 순서다.</summary>
        public static int3 Offset(int side)
        {
            int3 offset = 0;
            offset[side / 2] = (side & 1) == 0 ? 1 : -1;
            return offset;
        }
    }
}
