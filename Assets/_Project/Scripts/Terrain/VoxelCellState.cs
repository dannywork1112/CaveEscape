namespace CaveEscape
{
    /// <summary>지형 격자 한 칸의 상태. Burst 잡에서도 읽으므로 상수로 둔다.</summary>
    public static class VoxelCellState
    {
        public const byte Empty = 0;
        public const byte Solid = 1;
        public const byte Falling = 2; // 받침이 끊겨 낙하를 기다린다
    }
}
