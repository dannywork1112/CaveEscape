using System;
using System.Collections.Generic;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CaveEscape
{
    /// <summary>
    /// 지형에 놓이는 설비. 지금은 파이프 설치대 하나다. 방 2~10번에 설치대가 있고,
    /// 앞 방까지 파이프가 이어져 있을 때 돈을 내고 설치하면 그 방에도 분쇄기 입구가 생긴다.
    /// </summary>
    public sealed class CaveDevices : IDisposable
    {
        static CavePipeRules Rules => GameData.Pipes;

        readonly RuntimeResources _resources = new RuntimeResources();

        readonly List<PipePad> _pads = new List<PipePad>();
        readonly GameFx _fx;
        readonly EntityQuery _sellQuery;
        readonly PipeMaterials _materials;

        /// <summary>설치 결과처럼 화면에 알릴 문구와 보이는 시간 (초).</summary>
        public event Action<string, float> Hinted;

        // 바깥에서 쓰는 곳

        public static Vector3 PadCenter(int room) => (Vector3)CaveLayout.RoomWorld(room) + new Vector3(Rules.PadOffset, 0f, 0f);

        /// <summary>이 방의 설치대와 겹쳐서 장식을 놓으면 안 되는 자리인가.</summary>
        public static bool NearPad(int room, Vector3 point)
        {
            if (Rules.CostOf(room) <= 0) return false;
            Vector3 c = PadCenter(room);
            float dx = point.x - c.x, dz = point.z - c.z;
            return dx * dx + dz * dz < Rules.KeepClear * Rules.KeepClear;
        }

        public bool Connected(int room) => room <= 1 || (FindPad(room) != null && FindPad(room).On);

        public CaveDevices(Transform parent, GameFx fx)
        {
            _fx = fx;
            _sellQuery = World.DefaultGameObjectInjectionWorld.EntityManager.CreateEntityQuery(typeof(VoxelSell));
            _materials = new PipeMaterials(_resources, null);

            // 씬에 미리 배치한 설치대(Tools > Cave Escape > 동굴 맵 > 설치대 배치)가 있으면 그것을 쓰고, 없으면 실행할 때 만든다.
            CavePadMarker[] placed = Object.FindObjectsByType<CavePadMarker>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (placed.Length > 0)
            {
                foreach (CavePadMarker marker in placed)
                {
                    var pad = new PipePad(marker.Room, marker.transform.position, marker.Tinted, marker.Glow);
                    _pads.Add(pad);
                    pad.SetOn(false, _materials);
                }

                return;
            }

            foreach (PipeSite site in Rules.Sites) _pads.Add(PipePadBuilder.Build(site.Room, parent, _materials));
        }

        public void Dispose() => _resources.Release();

        /// <summary>에디터 전용: 모든 설치대를 parent 아래에 만든다. 재질은 persist가 에셋으로 저장해 돌려준다.</summary>
        public static void Bake(Transform parent, Func<Material, Material> persist)
        {
            var materials = new PipeMaterials(new RuntimeResources(), persist);
            foreach (PipeSite site in Rules.Sites) PipePadBuilder.Build(site.Room, parent, materials);
        }

        public void ResetAll()
        {
            foreach (PipePad pad in _pads) pad.SetOn(false, _materials);
            SyncBuffer();
        }

        // 사용

        /// <summary>발밑의 설치대를 설치한다. 가까운 설치대가 없으면 아무것도 하지 않는다.</summary>
        public bool Interact(Vector3 feet, Wallet wallet)
        {
            PipePad pad = NearestOff(feet);
            if (pad == null) return false;

            int cost = Rules.CostOf(pad.Room);
            if (!Connected(pad.Room - 1))
            {
                Hinted?.Invoke(StringTable.Get(TextKey.PipeNeedPreviousHint), Rules.HintSeconds);
                _fx.Deny();
                return false;
            }

            if (!wallet.TrySpend(cost))
            {
                Hinted?.Invoke(string.Format(StringTable.Get(TextKey.PipeNotEnoughHint), cost), Rules.HintSeconds);
                _fx.Deny();
                return false;
            }

            pad.SetOn(true, _materials);
            SyncBuffer();
            _fx.Buy();
            _fx.Chime();
            Hinted?.Invoke(StringTable.Get(TextKey.PipeInstalledHint), Rules.InstalledSeconds);
            return true;
        }

        /// <summary>설치한 방 번호들.</summary>
        public int[] Installed()
        {
            var rooms = new List<int>();
            foreach (PipePad pad in _pads)
                if (pad.On) rooms.Add(pad.Room);
            return rooms.ToArray();
        }

        public void Restore(int[] rooms)
        {
            foreach (PipePad pad in _pads) pad.SetOn(rooms != null && Array.IndexOf(rooms, pad.Room) >= 0, _materials);
            SyncBuffer();
        }

        PipePad NearestOff(Vector3 feet)
        {
            PipePad best = null;
            float bestDistance = Rules.Reach * Rules.Reach;
            foreach (PipePad pad in _pads)
            {
                if (pad.On) continue;
                float dx = pad.Center.x - feet.x, dz = pad.Center.z - feet.z;
                if (Mathf.Abs(pad.Center.y - feet.y) > Rules.HeightTolerance) continue;
                float d = dx * dx + dz * dz;
                if (d <= bestDistance) { best = pad; bestDistance = d; }
            }

            return best;
        }

        PipePad FindPad(int room)
        {
            foreach (PipePad pad in _pads) if (pad.Room == room) return pad;
            return null;
        }

        // 화면

        public void DrawPrompt(float cx, Vector3 feet, long money)
        {
            PipePad pad = NearestOff(feet);
            if (pad == null) return;

            int cost = Rules.CostOf(pad.Room);
            string text;
            if (!Connected(pad.Room - 1)) text = StringTable.Get(TextKey.PipeNeedPreviousPrompt);
            else if (money >= cost) text = string.Format(StringTable.Get(TextKey.PipeInstallPrompt), cost);
            else text = string.Format(StringTable.Get(TextKey.PipePricePrompt), cost, money);
            bool blocked = !Connected(pad.Room - 1) || money < cost;
            PixelUi.Toast(cx, PixelUi.ScreenHeight * 0.5f + Rules.PromptOffsetY, text, blocked ? PixelUi.Bad : PixelUi.Accent, Rules.PromptFontSize);
        }

        public void DrawMinimap(Rect rect) => PipeMapView.Draw(rect, _pads);

        // 분쇄기 입구 등록

        void SyncBuffer()
        {
            if (_sellQuery.IsEmptyIgnoreFilter) return;
            EntityManager em = World.DefaultGameObjectInjectionWorld.EntityManager;
            var sellEntity = _sellQuery.GetSingletonEntity();
            if (!em.HasBuffer<SellPad>(sellEntity)) return;

            DynamicBuffer<SellPad> buffer = em.GetBuffer<SellPad>(sellEntity);
            buffer.Clear();
            foreach (PipePad pad in _pads)
                if (pad.On) buffer.Add(new SellPad { Center = (float3)pad.Center });
        }
    }
}
