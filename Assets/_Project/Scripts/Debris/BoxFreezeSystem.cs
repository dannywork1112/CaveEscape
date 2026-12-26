using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Physics.Systems;
using Unity.Rendering;
using Unity.Transforms;
using EcsEntity = Unity.Entities.Entity;

namespace CaveEscape
{
    /// <summary>
    /// Unity Physics에는 PhysX 같은 sleep이 없다. 일정 시간 느렸던 박스는 PhysicsVelocity를 떼어
    /// 정적 충돌체로 바꿔 시뮬레이션 비용을 없앤다.
    /// </summary>
    [UpdateInGroup(typeof(AfterPhysicsSystemGroup))]
    public partial struct BoxFreezeSystem : ISystem
    {
        EntityQuery _settled;

        public void OnCreate(ref SystemState state)
        {
            _settled = SystemAPI.QueryBuilder().WithAll<BoxSettled, PhysicsVelocity>().Build();
            state.RequireForUpdate<BoxSettings>();
        }

        public void OnUpdate(ref SystemState state)
        {
            if (!SystemAPI.GetSingleton<BoxCommand>().Freeze) return;
            BoxSettings settings = SystemAPI.GetSingleton<BoxSettings>();

            state.Dependency = new BoxRestJob
            {
                Dt = SystemAPI.Time.DeltaTime,
                SpeedSq = settings.RestSpeedSq,
                SpinSq = settings.RestSpinSq,
                Delay = settings.RestDelay,
            }.ScheduleParallel(state.Dependency);
            state.Dependency.Complete();

            NativeArray<EcsEntity> entities = _settled.ToEntityArray(Allocator.Temp);
            if (entities.Length == 0) return;

            state.EntityManager.RemoveComponent<PhysicsVelocity>(entities);
            state.EntityManager.AddComponent<BoxFrozen>(entities);
        }
    }
}
