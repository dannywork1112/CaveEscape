using Unity.Burst;
using Unity.Burst.Intrinsics;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using EcsEntity = Unity.Entities.Entity;

namespace CaveEscape
{
    /// <summary>분쇄기로 빨려 들어가는 조각. 물리 없이 정해진 길을 따라간다.</summary>
    public struct BoxSold : IComponentData
    {
        public float3 Start;
        public float3 End;
        public float ScaleFrom;
        public float ScaleTo;
        public float Age;
        public float Duration;
    }
}
