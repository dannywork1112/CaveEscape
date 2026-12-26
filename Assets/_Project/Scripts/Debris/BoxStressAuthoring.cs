using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Rendering;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>서브씬에 하나만 둔다. 설정, 명령, 물리 설정을 굽는다.</summary>
    public class BoxStressAuthoring : MonoBehaviour
    {
        public GameObject BoxPrefab;

        [Header("규모")]
        public int MaxCount = 200000;
        public float RoomHalf = 50f;
        public float Spacing = 1.1f;

        [Header("물리")]
        [Range(20, 60)] public int StepRate = 50;
        [Range(1, 8)] public int SolverIterations = 3;

        [Header("정지한 박스 굳히기")]
        public float RestSpeed = 0.25f;
        public float RestSpin = 0.8f;
        public float RestDelay = 0.5f;

        class Baker : Baker<BoxStressAuthoring>
        {
            public override void Bake(BoxStressAuthoring a)
            {
                if (a.BoxPrefab == null) return;

                var entity = GetEntity(TransformUsageFlags.None);
                AddComponent(entity, new BoxSettings
                {
                    Prefab = GetEntity(a.BoxPrefab, TransformUsageFlags.Dynamic),
                    MaxCount = a.MaxCount,
                    RoomHalf = a.RoomHalf,
                    Spacing = a.Spacing,
                    TimeStep = 1f / a.StepRate,
                    RestSpeedSq = a.RestSpeed * a.RestSpeed,
                    RestSpinSq = a.RestSpin * a.RestSpin,
                    RestDelay = a.RestDelay,
                });
                AddComponent(entity, new BoxCommand { Freeze = true });

                PhysicsStep step = PhysicsStep.Default;
                step.Gravity = new float3(0f, -9.81f, 0f);
                step.SolverIterationCount = a.SolverIterations;
                step.MultiThreaded = 1;
                step.IncrementalStaticBroadphase = true;   // 굳은 박스는 트리를 다시 만들지 않는다
                step.MaxDynamicDepenetrationVelocity = 3f; // 겹쳤을 때 튀어 나가는 것을 줄인다
                AddComponent(entity, step);
            }
        }
    }
}
