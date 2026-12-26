using Unity.Entities;
using Unity.Mathematics;

namespace CaveEscape
{
    /// <summary>VoxelSystem이 남기는 타격 결과. 컨트롤러가 읽어 알림, 소리, 화면 효과로 보여 준다.</summary>
    public struct VoxelFeedback : IComponentData
    {
        public int Tick;      // 타격이 약해 벽이 깨지지 않았다는 알림이 생길 때마다 증가
        public float Need;    // 겨눈 벽이 요구하는 강도

        public int HitTick;   // 타격이 처리될 때마다 증가. 아래 값은 마지막 타격의 결과
        public float3 HitPoint, HitNormal;
        public int HitCount, HitTier;
        public float4 HitColor;
        public bool HitBlocked;
        public bool HitSoft;  // 검기처럼 화면을 멈추지 않는 타격
    }
}
