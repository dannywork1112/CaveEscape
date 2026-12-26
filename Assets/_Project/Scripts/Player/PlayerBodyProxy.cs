using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;

namespace CaveEscape
{
    /// <summary>
    /// 물리 세계에 두는 캐릭터의 대리 캡슐과, 떨어진 조각에 캐릭터가 막히는지의 검사.
    /// 캡슐은 직접 옮기는 정적 물체라 조각에 밀리지 않고, 조각이 몸 안으로 쌓이지 않게 한다.
    /// </summary>
    public sealed class PlayerBodyProxy : IDisposable
    {
        readonly DigEcs _ecs;
        readonly PlayerMoveSettings _settings;
        readonly HashSet<Unity.Entities.Entity> _inside = new();
        NativeList<Unity.Physics.DistanceHit> _hits;
        Unity.Entities.Entity _body;
        BlobAssetReference<Unity.Physics.Collider> _collider;

        public PlayerBodyProxy(DigEcs ecs, PlayerMoveSettings settings)
        {
            _ecs = ecs;
            _settings = settings;
            _hits = new NativeList<Unity.Physics.DistanceHit>(64, Allocator.Persistent);
        }

        /// <summary>캡슐을 발 위치로 옮긴다. 없으면 만든다.</summary>
        public void Follow(float3 feet)
        {
            if (!_ecs.IsAlive) return;
            EntityManager em = _ecs.World.EntityManager;
            float radius = GameData.Player.BodyRadius, bodyHeight = GameData.Player.BodyHeight;

            if (_body == Unity.Entities.Entity.Null || !em.Exists(_body))
            {
                if (!_collider.IsCreated)
                    _collider = Unity.Physics.CapsuleCollider.Create(
                        new Unity.Physics.CapsuleGeometry
                        {
                            Vertex0 = new float3(0f, -(bodyHeight * 0.5f - radius), 0f),
                            Vertex1 = new float3(0f, bodyHeight * 0.5f - radius, 0f),
                            Radius = radius,
                        },
                        new Unity.Physics.CollisionFilter { BelongsTo = VoxelVacuumSystem.PlayerGroup, CollidesWith = ~0u, GroupIndex = 0 },
                        Unity.Physics.Material.Default);

                _body = em.CreateEntity(typeof(Unity.Transforms.LocalTransform), typeof(Unity.Physics.PhysicsCollider), typeof(Unity.Physics.PhysicsWorldIndex));
                em.SetComponentData(_body, new Unity.Physics.PhysicsCollider { Value = _collider });
            }

            float3 center = feet + new float3(0f, bodyHeight * 0.5f, 0f);
            em.SetComponentData(_body, Unity.Transforms.LocalTransform.FromPosition(center));
        }

        /// <summary>
        /// 지금 이미 겹쳐 있는 조각을 기억한다. 이 조각은 막는 것으로 치지 않아서, 조각이 몸 위로 떨어져도 갇히지 않는다.
        /// </summary>
        public void RememberOverlaps(float3 feet, float halfWidth, float height) => Overlap(feet, halfWidth, height, true);

        /// <summary>이 위치의 걷기용 상자가 새 조각에 막히는가.</summary>
        public bool Blocked(float3 feet, float halfWidth, float height) => Overlap(feet, halfWidth, height, false);

        bool Overlap(float3 feet, float halfWidth, float height, bool collect)
        {
            if (collect) _inside.Clear();
            if (!_settings.CollideDebris || _ecs.Debris.IsEmptyIgnoreFilter || _ecs.PhysicsWorld.IsEmptyIgnoreFilter || !_hits.IsCreated) return false;

            Unity.Physics.CollisionWorld world = _ecs.PhysicsWorld.GetSingleton<Unity.Physics.PhysicsWorldSingleton>().CollisionWorld;
            var filter = new Unity.Physics.CollisionFilter { BelongsTo = ~0u, CollidesWith = ~0u, GroupIndex = 0 };
            // 발이 조각 윗면에 닿기만 해도 막히지 않도록 상자를 아주 조금 줄여서 검사한다.
            float3 center = feet + new float3(0f, height * 0.5f, 0f);
            float3 half = new float3(halfWidth - 0.01f, height * 0.5f - 0.01f, halfWidth - 0.01f);
            _hits.Clear();
            world.OverlapBox(center, quaternion.identity, half, ref _hits, filter);

            EntityManager em = _ecs.World.EntityManager;
            for (int i = 0; i < _hits.Length; i++)
            {
                Unity.Entities.Entity hit = _hits[i].Entity;
                if (!em.Exists(hit) || !em.HasComponent<BoxTag>(hit)) continue;
                if (em.HasComponent<BoxSucked>(hit) || em.HasComponent<BoxPulled>(hit) || em.HasComponent<BoxSold>(hit)) continue;

                if (collect) _inside.Add(hit);
                else if (!_inside.Contains(hit)) return true;
            }
            return false;
        }

        public void Dispose()
        {
            if (_ecs.IsAlive && _body != Unity.Entities.Entity.Null && _ecs.World.EntityManager.Exists(_body))
                _ecs.World.EntityManager.DestroyEntity(_body);
            _body = Unity.Entities.Entity.Null;
            if (_collider.IsCreated) _collider.Dispose();
            if (_hits.IsCreated) _hits.Dispose();
        }
    }
}
