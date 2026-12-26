using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 동굴 꾸미기의 진행: 후처리·방 장식·먼지를 실행할 때 만들고, 멀어진 방을 끄고 파낸 천장의 장식을 지운다.
    /// 에셋은 필요 없다. 모양은 <see cref="CaveRoomBuilder"/> 등 Cave/Decor의 클래스가 만든다.
    /// </summary>
    public class CaveDecor : MonoBehaviour
    {
        readonly List<RoomDecor> _rooms = new List<RoomDecor>();
        readonly List<HangingDecor> _hanging = new List<HangingDecor>();
        readonly RuntimeResources _resources = new RuntimeResources();
        Transform _bakeParent; // 에디터에서 씬에 미리 배치할 때만 값이 있다
        EntityQuery _gridQuery;
        Transform _eye;
        float _nextCheck;

        /// <summary>에디터에서 미리 배치할 때, 만든 메시와 재질을 에셋으로 저장해 돌려주는 함수.</summary>
        public System.Func<Mesh, Mesh> PersistMesh { get; set; }
        public System.Func<Material, Material> PersistMaterial { get; set; }

        static CaveDecorRules Rules => GameData.Decor;

        public void Init()
        {
            _eye = Camera.main != null ? Camera.main.transform : transform;
            _gridQuery = World.DefaultGameObjectInjectionWorld.EntityManager.CreateEntityQuery(typeof(VoxelGrid));

            CavePostProcessing.Build(transform, _resources);
            // 씬에 미리 배치한 장식(Tools > Cave Escape > 동굴 맵 > 장식 배치)이 있으면 그것을 쓰고, 없으면 실행할 때 만든다.
            CaveRoomDecor[] placed = FindObjectsByType<CaveRoomDecor>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (placed.Length > 0) BindPlaced(placed);
            else BuildRooms(transform);

            DustMotes.Create(_eye, _resources);
            Refresh(true);
        }

        /// <summary>에디터 전용: 모든 방의 장식을 parent 아래에 만든다. 실행 중에는 쓰지 않는다.</summary>
        public void Bake(Transform parent)
        {
            _bakeParent = parent;
            BuildRooms(parent);
        }

        void BuildRooms(Transform parent)
        {
            var builder = new CaveRoomBuilder(
                Keep(SpikeMesh.Create(Rules.SpikeSides.x)),
                Keep(SpikeMesh.Create(Rules.SpikeSides.y)),
                Keep(SpikeMesh.Create(Rules.SpikeSides.z)),
                new DecorMaterials(_resources, PersistMaterial), _hanging, _bakeParent != null);
            for (int i = 0; i < CaveLayout.Rooms.Length; i++) _rooms.Add(builder.Build(i, parent));
        }

        /// <summary>에디터 굽기면 에셋으로 저장하고, 실행 중이면 나중에 지울 목록에 넣는다.</summary>
        Mesh Keep(Mesh mesh) => PersistMesh != null ? PersistMesh(mesh) : _resources.Own(mesh);

        void OnDestroy() => _resources.Release();

        void BindPlaced(CaveRoomDecor[] placed)
        {
            foreach (CaveRoomDecor room in placed)
                _rooms.Add(new RoomDecor(room.gameObject, room.Center, room.GetComponentInChildren<Light>(true)));
            foreach (CaveHanging h in FindObjectsByType<CaveHanging>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                _hanging.Add(new HangingDecor(h.gameObject, h.transform.position + Vector3.up * Rules.AnchorHeight));
        }

        void Update()
        {
            if (Time.unscaledTime < _nextCheck) return;
            _nextCheck = Time.unscaledTime + Rules.RefreshInterval;
            Refresh(false);
        }

        // 주기적 정리

        void Refresh(bool first)
        {
            Vector3 eye = _eye.position;

            // 멀리 있는 방의 장식과 조명은 꺼 둔다
            foreach (RoomDecor room in _rooms)
            {
                float d = Vector3.Distance(new Vector3(eye.x, 0f, eye.z), new Vector3(room.Center.x, 0f, room.Center.z));
                bool near = d < Rules.CullDistance;
                if (room.Root.activeSelf != near) room.Root.SetActive(near);
            }

            // 플레이어가 천장을 파내면 매달린 장식도 사라진다
            if (first || _gridQuery.IsEmptyIgnoreFilter) return;
            VoxelGrid grid = _gridQuery.GetSingleton<VoxelGrid>();
            if (!grid.Cells.IsCreated || grid.Shape != TerrainShape.Cave) return;
            for (int i = _hanging.Count - 1; i >= 0; i--)
            {
                HangingDecor h = _hanging[i];
                if (h.Target == null) { _hanging.RemoveAt(i); continue; }
                if (!h.Target.activeInHierarchy) continue;
                if (!grid.IsSolid(grid.ToCell(h.Anchor)))
                {
                    Destroy(h.Target);
                    _hanging.RemoveAt(i);
                }
            }
        }
    }
}
