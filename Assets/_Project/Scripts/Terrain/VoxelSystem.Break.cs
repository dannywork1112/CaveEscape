using Unity.Burst;
using Unity.Collections;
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
    // VoxelSystem의 파괴 뒤처리: 조각 만들기, 드러난 블록, 붕괴.
    public partial struct VoxelSystem
    {
        /// <summary>블록을 없애고 그 자리에 조각을 만든 뒤, 새로 드러난 블록을 엔티티로 만든다.</summary>
        void Break(EntityManager em, in VoxelSettings settings, in BoxSettings box, NativeList<int> removed,
            int split, float3 from, float push, float3 impact, float3 side,
            float3 surface, float surfaceBias, float lift, float2 speedRange, float2 spin, bool drop)
        {
            if (removed.Length == 0) return;

            var doomed = new NativeList<EcsEntity>(removed.Length, Allocator.Temp);
            for (int k = 0; k < removed.Length; k++)
            {
                int i = removed[k];
                _grid[i] = VoxelCellState.Empty;
                if (_entities[i] != EcsEntity.Null) doomed.Add(_entities[i]);
                _entities[i] = EcsEntity.Null;
            }

            if (doomed.Length > 0) em.DestroyEntity(doomed.AsArray()); // 한 번에 지운다

            TerrainRules rules = Rules;
            int per = split * split * split;
            int room = math.max(0, box.MaxCount - _debris.CalculateEntityCount());
            int count = drop ? math.min(removed.Length * per, room) : 0;
            if (count > 0)
            {
                NativeArray<EcsEntity> pieces = em.Instantiate(box.Prefab, count, Allocator.Temp);
                float size = _cell / split;
                float3 sideAxis = math.normalizesafe(side);
                var random = Random.CreateFromIndex((uint)removed[0] + 1u);
                for (int n = 0; n < count; n++)
                {
                    int3 c = Coord(removed[n / per]);
                    int s = n % per;
                    var sub = new int3(s % split, s / split % split, s / (split * split));
                    float3 position = Origin() + ((float3)c + ((float3)sub + 0.5f) / split) * _cell;

                    // 살짝 작게 만들어 이웃 블록과 처음부터 겹치지 않게 한다.
                    LocalTransform spawned = LocalTransform.FromPositionRotationScale(position, quaternion.identity, size * rules.DebrisScale);
                    em.SetComponentData(pieces[n], spawned);
                    em.SetComponentData(pieces[n], new LocalToWorld { Value = spawned.ToMatrix() }); // 프리팹의 LocalToWorld가 한 프레임 그려지지 않게 바로 맞춘다
                    // 타격점보다 왼쪽 조각은 왼쪽으로, 오른쪽 조각은 오른쪽으로. 약간의 무작위를 섞는다.
                    float lean = math.clamp(math.dot(position - impact, sideAxis), -1f, 1f) + random.NextFloat(-rules.LeanJitter, rules.LeanJitter);
                    float3 outward = math.normalizesafe(math.lerp(math.normalizesafe(position - from), surface, surfaceBias));
                    float3 velocity = outward * push + side * lean;
                    velocity.y += lift * random.NextFloat(rules.LiftRange.x, rules.LiftRange.y);
                    velocity *= random.NextFloat(speedRange.x, speedRange.y); // 조각마다 속도를 다르게 해서 한꺼번에 뭉쳐 날지 않게 한다
                    em.SetComponentData(pieces[n], new PhysicsVelocity
                    {
                        Linear = velocity,
                        Angular = random.NextFloat3Direction() * random.NextFloat(spin.x, spin.y),
                    });
                    em.SetComponentData(pieces[n], new URPMaterialPropertyBaseColor { Value = VoxelColors.Debris(ColorOf(c), random.NextFloat(rules.DebrisShadeRange.x, rules.DebrisShadeRange.y)) });
                }
            }

            // 새로 드러난 블록을 모아서 한 번에 만든다. 같은 칸이 여러 번 모이므로 정렬해서 걸러낸다.
            var exposed = new NativeList<int>(removed.Length * 2, Allocator.Temp);
            for (int k = 0; k < removed.Length; k++)
            {
                int3 c = Coord(removed[k]);
                for (int face = 0; face < 6; face++)
                {
                    int3 n = c + VoxelFaces.Offset(face);
                    if (!Inside(n)) continue;

                    int i = Index(n);
                    if (_grid[i] != VoxelCellState.Empty && _entities[i] == EcsEntity.Null) exposed.Add(i);
                }
            }

            if (exposed.Length == 0) return;

            exposed.AsArray().Sort();
            int unique = 0;
            for (int k = 0; k < exposed.Length; k++)
            {
                if (k == 0 || exposed[k] != exposed[k - 1]) exposed[unique++] = exposed[k];
            }

            NativeArray<EcsEntity> blocks = em.Instantiate(settings.BlockPrefab, unique, Allocator.Temp);
            for (int k = 0; k < unique; k++) Place(em, blocks[k], exposed[k]);
        }

        /// <summary>깬 칸을 때린 방향으로 튀는 조각으로 바꾸고, 주변에 굳어 있던 조각을 깨운다.</summary>
        void Scatter(ref SystemState state, in VoxelSettings settings, in BoxSettings box, in VoxelCommand command,
            NativeList<int> removed, int split, float3 point, float3 direction, float3 surface, float wakeRadius)
        {
            Break(state.EntityManager, settings, box, removed, split,
                point - direction * Rules.ThrowSourceOffset, command.Push,
                point, math.normalizesafe(math.cross(math.up(), direction)) * command.Spread,
                surface, command.SurfaceBias, command.Lift, command.SpeedRange, command.Spin, !command.NoDrop);
            WakeDebris(ref state, point, wakeRadius);
        }

        /// <summary>조각을 남기지 않고 칸을 없앤다.</summary>
        void Erase(EntityManager em, in VoxelSettings settings, in BoxSettings box, NativeList<int> removed) =>
            Break(em, settings, box, removed, 1, float3.zero, 0f, float3.zero, float3.zero, float3.zero,
                  0f, 0f, new float2(1f, 1f), float2.zero, false);

        // 붕괴

        /// <summary>지운 칸과 닿아 있던 블록만 받침을 확인한다. 격자 전체를 훑지 않는다. 넘긴 배열은 여기서 해제한다.</summary>
        void CheckSupport(NativeArray<int> removed)
        {
            new VoxelSupportJob { Grid = _grid, Dim = _dim, Removed = removed, FallingCells = _falling }.Run();
            removed.Dispose();
        }

        /// <summary>받침이 끊긴 블록을 한 스텝에 일정 수씩 조각으로 바꾼다. (한꺼번에 바꾸면 멈칫한다)</summary>
        void Fall(ref SystemState state, in VoxelSettings settings, in BoxSettings box, in VoxelCommand command)
        {
            var removed = new NativeList<int>(Allocator.Temp);
            float3 min = float.MaxValue, max = float.MinValue;
            while (removed.Length < Rules.FallPerStep && _falling.TryDequeue(out int i))
            {
                if (_grid[i] != VoxelCellState.Falling) continue; // 그사이에 맞아서 없어진 칸

                removed.Add(i);
                min = math.min(min, Center(Coord(i)));
                max = math.max(max, Center(Coord(i)));
            }

            if (removed.Length == 0) return;

            Break(state.EntityManager, settings, box, removed, 1, (min + max) * 0.5f, 0f, float3.zero, float3.zero, float3.zero, 0f, 0f, new float2(1f, 1f), float2.zero, !command.NoDrop);

            float3 middle = (min + max) * 0.5f;
            middle.y = min.y;
            WakeDebris(ref state, middle, math.length(max.xz - min.xz) * 0.5f + Rules.WakeMargin);
        }

        /// <summary>지운 블록 위에 굳어 있던 조각을 다시 동적으로 만든다.</summary>
        void WakeDebris(ref SystemState state, float3 center, float radius)
        {
            new BoxMarkWakeJob { Center = center, Radius = radius }.ScheduleParallel(state.Dependency).Complete();

            NativeArray<EcsEntity> entities = _wake.ToEntityArray(Allocator.Temp);
            if (entities.Length == 0) return;

            state.EntityManager.RemoveComponent<BoxFrozen>(entities);
            state.EntityManager.AddComponent<PhysicsVelocity>(entities);
        }
    }
}
