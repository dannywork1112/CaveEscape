using Unity.Entities;
using Unity.Mathematics;

namespace CaveEscape
{
    /// <summary>서브씬에 미리 구운 동굴 블록이 어느 격자 칸의 것인지 알려 준다.</summary>
    public struct CaveBlockIndex : IComponentData
    {
        public int Index;
    }

    /// <summary>서브씬에 미리 구운 동굴 블록 묶음의 정보. 지금 설계와 맞는지 비교하는 데 쓴다.</summary>
    public struct CaveBakedBlocks : IComponentData
    {
        public int Signature;
        public int3 Dim;
        public float Cell;
        public int Count;
    }
}
