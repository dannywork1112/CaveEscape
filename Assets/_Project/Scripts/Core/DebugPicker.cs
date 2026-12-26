using System.Collections.Generic;
using System.Text;
using Unity.Collections;
using Unity.Entities;
using Unity.Rendering;
using Unity.Transforms;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CaveEscape
{
    /// <summary>
    /// 디버그용 물체 찾기. F6을 누르면 화면 가운데(조준점) 광선이 지나가는 그려진 물체를 가까운 순서로 로그에 남긴다.
    /// 엔티티(이름 없이 번호만 있는 물체)와 일반 GameObject를 모두 찾고, 엔티티는 크기와 붙은 컴포넌트 이름까지 적는다.
    /// "이 박스가 어디서 나왔는지" 모를 때 쓴다. <see cref="DebugBootstrap"/>이 디버그 빌드에서만 붙인다.
    /// </summary>
    public sealed class DebugPicker : MonoBehaviour
    {
        const int MaxReport = 6; // 가까운 물체를 이 개수까지 적는다

        /// <summary>조준선에 걸린 물체 하나의 거리와 설명.</summary>
        struct Hit
        {
            public float Distance;
            public string Text;
        }

        readonly List<Hit> _hits = new List<Hit>();

        void Update()
        {
            Keyboard key = Keyboard.current;
            Camera camera = Camera.main;
            if (key == null || camera == null || !key.f6Key.wasPressedThisFrame) return;

            var ray = new Ray(camera.transform.position, camera.transform.forward);
            _hits.Clear();
            FindGameObjects(ray);
            FindEntities(ray);
            _hits.Sort((a, b) => a.Distance.CompareTo(b.Distance));

            var sb = new StringBuilder("[물체 찾기] 조준점 광선이 지나는 그려진 물체 (가까운 순)\n");
            for (int i = 0; i < _hits.Count && i < MaxReport; i++) sb.Append($"{i + 1}. {_hits[i].Distance:0.00}m  {_hits[i].Text}\n");
            if (_hits.Count == 0) sb.Append("없음");
            Debug.Log(sb.ToString());
        }

        void FindGameObjects(Ray ray)
        {
            foreach (Renderer renderer in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (!renderer.enabled || !renderer.gameObject.activeInHierarchy) continue;
                if (!renderer.bounds.IntersectRay(ray, out float distance)) continue;

                _hits.Add(new Hit { Distance = distance, Text = $"GameObject {PathOf(renderer.transform)}  크기 {renderer.bounds.size:0.##}" });
            }
        }

        static string PathOf(Transform t)
        {
            string path = t.name;
            while (t.parent != null)
            {
                t = t.parent;
                path = t.name + "/" + path;
            }

            return path;
        }

        void FindEntities(Ray ray)
        {
            World world = World.DefaultGameObjectInjectionWorld;
            if (world == null || !world.IsCreated) return;

            EntityManager em = world.EntityManager;
            using EntityQuery query = em.CreateEntityQuery(typeof(WorldRenderBounds));
            using NativeArray<Unity.Entities.Entity> entities = query.ToEntityArray(Allocator.Temp);
            using NativeArray<WorldRenderBounds> bounds = query.ToComponentDataArray<WorldRenderBounds>(Allocator.Temp);

            for (int i = 0; i < entities.Length; i++)
            {
                var box = new Bounds((Vector3)bounds[i].Value.Center, (Vector3)(bounds[i].Value.Extents * 2f));
                if (!box.IntersectRay(ray, out float distance)) continue;

                Unity.Entities.Entity entity = entities[i];
                var sb = new StringBuilder($"엔티티 {entity.Index}:{entity.Version}  그려진 크기 {box.size:0.##}");
                if (em.HasComponent<LocalTransform>(entity)) sb.Append($"  LocalTransform.Scale {em.GetComponentData<LocalTransform>(entity).Scale:0.###}");
                if (em.HasComponent<LocalToWorld>(entity)) sb.Append($"  LocalToWorld 열 길이 {em.GetComponentData<LocalToWorld>(entity).Value.c0.x:0.###}");
                sb.Append("\n     컴포넌트: ");
                using NativeArray<ComponentType> types = em.GetComponentTypes(entity, Allocator.Temp);
                for (int t = 0; t < types.Length; t++) sb.Append(types[t].GetManagedType()?.Name ?? "?").Append(t < types.Length - 1 ? ", " : "");
                _hits.Add(new Hit { Distance = distance, Text = sb.ToString() });
            }
        }
    }
}
