using System;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 동굴(던전) 제어: 단서 진행, 출구, 지도, 조명, 장식, 설비. 플레이어를 직접 알지 않고,
    /// 발 위치는 인자로 받고 진행 결과는 이벤트로 알린다.
    /// </summary>
    public sealed class CaveManager : IDisposable, ISaveable
    {
        static CaveConfig Config => GameData.Cave;

        readonly GameFx _fx;
        readonly EntityQuery _gridQuery;

        int _found;               // 지금까지 얻은 단서 수
        float _startTime;
        bool _cleared;
        float _clearTime;
        float _exitWarnUntil;

        float _mapRefresh;
        readonly RuntimeResources _resources = new RuntimeResources();
        readonly CaveLighting _lighting = new CaveLighting();
        readonly CaveHud _hud = new CaveHud();
        readonly CaveMarkers _markers;
        readonly CaveMinimap _map;
        readonly CaveDevices _devices;

        public CaveManager(GameObject host, GameFx fx)
        {
            _fx = fx;
            _gridQuery = World.DefaultGameObjectInjectionWorld.EntityManager.CreateEntityQuery(typeof(VoxelGrid));
            _startTime = Time.time;

            _lighting.Setup();
            host.AddComponent<CaveDecor>().Init();
            _map = new CaveMinimap(_resources);
            _markers = new CaveMarkers(_resources);
            _markers.ShowClue(1);
            _devices = new CaveDevices(host.transform, fx);
            _devices.Hinted += Hint;
            Hint(StringTable.Get(TextKey.StoryIntro), Config.IntroSeconds);
        }

        /// <summary>얻은 단서 수가 바뀌었다.</summary>
        public event Action<int> ClueFound;

        /// <summary>결과 화면이 켜졌다(true), 꺼졌다(false).</summary>
        public event Action<bool> ClearedChanged;

        public bool IsCleared => _cleared;
        public int FoundClues => _found;

        /// <summary>단서를 얻었거나 설비를 설치했다.</summary>
        public event Action ProgressChanged;

        public void Capture(SaveData data)
        {
            data.Clues = _found;
            data.PlaySeconds = Time.time - _startTime;
            data.Pipes = _devices.Installed();
        }

        /// <summary>얻을 때의 효과와 알림 없이 단서 상태만 되돌린다.</summary>
        public void Restore(SaveData data)
        {
            _found = data.Clues;
            _startTime = Time.time - data.PlaySeconds;
            _markers.ShowClue(_found + 1);
            _markers.ShowExit(_found >= CaveLayout.ClueCount);
            _devices.Restore(data.Pipes);
        }

        public void Dispose()
        {
            _devices.Dispose();
            _resources.Release();
        }

        /// <summary>지형이 새로 만들어지면(다시 시작 포함) 가 본 곳 기록을 지우고 새 위치부터 다시 그린다.</summary>
        public void ResetMap(Vector3 feet)
        {
            _map.Clear();
            _map.Refresh(_gridQuery, feet);
        }

        /// <summary>LateUpdate에서 부른다.</summary>
        public void AdaptLighting() => _lighting.Adapt(_gridQuery);

        // 진행

        public void Tick(Vector3 feet)
        {
            _markers.Spin();
            if (Time.unscaledTime >= _mapRefresh)
            {
                _mapRefresh = Time.unscaledTime + GameData.MarkerLook.RefreshInterval;
                _map.Refresh(_gridQuery, feet);
            }

            float3 exit = CaveLayout.RoomWorld(CaveLayout.ExitRoom);
            if (CaveMarkers.Near(feet, (Vector3)exit, Config.ExitReach))
            {
                if (_found >= CaveLayout.ClueCount) Clear();
                else _exitWarnUntil = Time.unscaledTime + 0.5f;
            }
        }

        /// <summary>단서 앞에 서 있으면 조사한다.</summary>
        public void Inspect(Vector3 feet)
        {
            if (!_cleared && _markers.CanInspect(feet)) TakeClue(feet);
        }

        /// <summary>디버그용: 다음 단서를 바로 얻는다.</summary>
        public void DebugNextClue(Vector3 feet)
        {
            if (!_cleared && _found < CaveLayout.ClueCount) TakeClue(feet);
        }

        /// <summary>설비(파이프 설치대)를 쓴다.</summary>
        public void Interact(Vector3 feet, Wallet wallet)
        {
            if (_devices.Interact(feet, wallet)) ProgressChanged?.Invoke();
        }

        void TakeClue(Vector3 feet)
        {
            _found++;
            _fx.Chime();
            ClueFound?.Invoke(_found);

            _markers.ShowClue(_found + 1);
            if (_found >= CaveLayout.ClueCount) _markers.ShowExit(true);

            string opened = WeaponUpgrades.OpenedAt(_found);
            string upgradeText = opened.Length > 0 ? string.Format(StringTable.Get(TextKey.StoryUpgradeOpened), opened) : StringTable.Get(TextKey.StoryUpgradeCheck);
            string found = string.Format(StringTable.Get(TextKey.StoryClueFound), _found, CaveLayout.ClueCount, StringTable.Get(TextKey.Clue(_found)));
            string next = _found < CaveLayout.ClueCount ? $"{upgradeText}\n{StringTable.Get(TextKey.StoryNextClueGuide)}" : StringTable.Get(TextKey.StoryExitGuide);
            _hud.Hint($"{found}\n{next}", Config.ClueSeconds);
            _map.Refresh(_gridQuery, feet);
            ProgressChanged?.Invoke();
        }

        void Hint(string text, float seconds) => _hud.Hint(text, seconds);

        void Clear()
        {
            _cleared = true;
            ClearedChanged?.Invoke(true);
            _clearTime = Time.time - _startTime;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        /// <summary>단서와 설비를 처음 상태로 되돌린다.</summary>
        public void Restart()
        {
            _cleared = false;
            ClearedChanged?.Invoke(false);
            _found = 0;
            _startTime = Time.time;
            _markers.ShowExit(false);
            _markers.ShowClue(1);
            _devices.ResetAll();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            _hud.Hint(StringTable.Get(TextKey.StoryRestarted), Config.RestartSeconds);
        }

        // 화면

        public void DrawGUI(Vector3 feet, float yaw, long money, float strikeStrength)
        {
            _map.Draw(_found, feet, yaw, _devices);

            float cx = PixelUi.ScreenWidth * 0.5f;
            _hud.DrawProgress(cx, _found, strikeStrength);

            float promptY = PixelUi.ScreenHeight * 0.5f + GameData.Hud.PromptOffsetY;
            if (_markers.CanInspect(feet))
                PixelUi.Toast(cx, promptY, StringTable.Get(TextKey.StoryInspectPrompt), PixelUi.Info);
            _devices.DrawPrompt(cx, feet, money);
            if (Time.unscaledTime < _exitWarnUntil)
                PixelUi.Toast(cx, promptY, string.Format(StringTable.Get(TextKey.StoryExitLocked), _found, CaveLayout.ClueCount), PixelUi.Bad);
            _hud.DrawHint(cx);

            if (_cleared) _hud.DrawClear(_clearTime);
        }
    }
}
