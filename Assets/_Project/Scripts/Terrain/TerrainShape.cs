namespace CaveEscape
{
    /// <summary>지형 종류 번호. VoxelCommand.Rebuild와 VoxelGrid.Shape가 쓴다. Burst 잡에서도 읽으므로 상수로 둔다.</summary>
    public static class TerrainShape
    {
        public const int None = 0;
        public const int Cave = 3;
    }
}
