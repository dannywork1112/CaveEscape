using Unity.Entities;

namespace CaveEscape
{
    /// <summary>끌려오는 중인 조각. 충돌체와 물리를 그대로 둔 채 속도만 입구 쪽으로 입힌다.</summary>
    public struct BoxPulled : IComponentData { }
}
