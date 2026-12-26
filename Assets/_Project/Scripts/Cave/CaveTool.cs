using Unity.Collections;
using Unity.Mathematics;

namespace CaveEscape
{
    /// <summary>던전 생성 도구. 상태 없이, 받은 배열에 동굴 지형을 채운다. 방 배치와 모양 규칙은 <see cref="CaveLayout"/>이 가진다.</summary>
    public static class CaveTool
    {
        /// <summary>미리 구운 지형이 있으면 읽고, 없으면 새로 만든다.</summary>
        public static void Load(NativeArray<byte> grid, int3 dim, float cell)
        {
            if (!CaveMapBake.TryLoad(grid, dim, cell)) Generate(grid, dim, cell);
        }

        /// <summary>흙으로 채운 뒤 방을 깎는다.</summary>
        public static void Generate(NativeArray<byte> grid, int3 dim, float cell) => CaveLayout.Fill(grid, dim, cell);
    }
}
