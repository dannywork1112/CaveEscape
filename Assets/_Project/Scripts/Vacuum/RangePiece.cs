using Unity.Entities;
using Unity.Mathematics;

namespace CaveEscape
{
    /// <summary>흡입 범위 안에 있는 조각 하나. 컨트롤러가 윤곽선을 그리는 데만 쓴다.</summary>
    [InternalBufferCapacity(0)]
    public struct RangePiece : IBufferElementData, System.IComparable<RangePiece>
    {
        public float3 Position;
        public float Scale;
        public quaternion Rotation;
        public float Distance; // 눈에서의 거리. 많을 때 가까운 것만 남기려고 쓴다

        public int CompareTo(RangePiece other) => Distance.CompareTo(other.Distance);
    }
}
