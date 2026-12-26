using Unity.Entities;
using Unity.Mathematics;

namespace CaveEscape
{
    /// <summary>특수 기술이 지형에 할 수 있는 일: 격자를 읽고, 연쇄 채굴과 검기로 깰 칸을 요청한다.</summary>
    public interface ISkillTerrain
    {
        /// <summary>요청을 주고받을 준비가 되었는가. 아래 버퍼는 이 값이 true일 때만 쓴다.</summary>
        bool HasBridge { get; }
        /// <summary>만들어진 지형이 있으면 돌려준다.</summary>
        bool TryGetGrid(out VoxelGrid grid);

        /// <summary>연쇄 채굴로 깰 칸. 보관하지 말고 쓸 때마다 받는다.</summary>
        DynamicBuffer<ChainCell> ChainCells { get; }
        void SetChainDirection(float3 direction);
        void SetChainLast(bool last);

        /// <summary>검기가 지나간 칸. 보관하지 말고 쓸 때마다 받는다.</summary>
        DynamicBuffer<WaveHit> WaveHits { get; }
        void SetWaveDirection(float3 direction);
    }
}
