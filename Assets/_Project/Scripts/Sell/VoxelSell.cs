using Unity.Burst;
using Unity.Burst.Intrinsics;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using EcsEntity = Unity.Entities.Entity;

namespace CaveEscape
{
    /// <summary>분쇄기. 값은 컨트롤러가 쓰고, Money와 Pouring은 VoxelSellSystem이 쓴다.</summary>
    public struct VoxelSell : IComponentData
    {
        public int PieceValue;    // 조각 하나 값
        public long Money;
        public bool Pouring;      // 지금 분쇄 중인가 (조금 지속된다)

        /// <summary>분쇄기 입구. 이 안에 들어온 조각은 갈려서 돈이 된다.</summary>
        public static float HalfX => GameData.SellRules.InletHalfX;
        public static float HalfZ => GameData.SellRules.InletHalfZ;
        public static float Top => GameData.SellRules.InletTop;

        /// <summary>시작 지점의 분쇄기 위치.</summary>
        public static float3 Center => CaveLayout.CrusherCenter;
    }
}
