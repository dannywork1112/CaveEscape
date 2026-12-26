using Unity.Burst;
using Unity.Burst.Intrinsics;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using EcsEntity = Unity.Entities.Entity;

namespace CaveEscape
{
    /// <summary>시작 지점의 분쇄기 말고 더 설치한 분쇄기 입구(파이프로 이은 방). 여기 들어온 조각도 팔린다.</summary>
    public struct SellPad : IBufferElementData
    {
        public float3 Center;
    }
}
