using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CaveEscape
{
    /// <summary>
    /// 게임의 규칙과 전체 흐름. 플레이어와 동굴을 만들어 연결하고, 한 프레임의 실행 순서를 정한다.
    /// 플레이어와 동굴을 함께 아는 곳은 여기뿐이다. 지형·조각 처리는 ECS 시스템이 담당한다.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("에셋")]
        [Tooltip("무기 목록. 첫 번째 무기만 가지고 시작한다")]
        [SerializeField] WeaponProfile[] _weapons;
        [SerializeField] VacuumProfile _vacuumProfile;

        readonly RuntimeResources _resources = new();

        // 상태와 규칙
        DigEcs _ecs;
        Wallet _wallet;
        Notice _notice;
        AttackTimer _timer;
        WeaponInventory _inventory;
        WeaponArsenal _arsenal;
        UpgradeShop _shop;
        SkillSet _skills;
        StrikeComposer _strikes;

        // 플레이어, 도구, 동굴, 판매
        Player _player;
        CaveManager _cave;
        StrikeRunner _strikeRunner;
        VacuumController _vacuum;
        SellStation _sell;

        // 화면
        GameCamera _camera;
        GameFx _fx;
        DigHud _hud;
        SkillGaugeHud _skillGauges;
        WeaponWheel _wheel;
        UpgradeMenu _menu;
        MoneyPopups _popups;
        WeaponViews _weaponViews;
        VacuumView _vacuumModel;
        RangeConeVisual _rangeVisual;
        BoxOutlineVisual _boxVisual;
        CrusherStandVisual _stand;
        SaveSession _save;
        readonly GameMenu _screen = new();
        int _oldFrameRate;
        bool _paused;

        [SerializeField, Tooltip("자동 저장 간격 (초)")] float _autoSaveSeconds = 60f;

        bool _freeze = true, _restartRequested, _vacuumDebug, _noDrop, _centerHudHidden;
        int _oldVSync;
        float _oldMaxDelta;

        /// <summary>흡입 범위 표시. F3 디버그 모드에서 C로 켠다.</summary>
        bool ShowVacuumRange => _vacuumDebug && PerfOverlay.DebugMode;
        bool ActionLocked => _skills.Busy || _timer.Swinging;

        // 생명 주기

        void Start()
        {
            _oldMaxDelta = Time.maximumDeltaTime;
            _oldVSync = QualitySettings.vSyncCount;
            _oldFrameRate = Application.targetFrameRate;
            QualitySettings.vSyncCount = 0;

            Camera view = Camera.main;
            view.nearClipPlane = GameData.Player.NearClip;
            _camera = new GameCamera(view);
            if (_vacuumProfile == null)
            {
                Debug.LogError("청소기 프로파일이 지정되지 않아 기본값으로 만듭니다.", this);
                _vacuumProfile = ScriptableObject.CreateInstance<VacuumProfile>();
            }

            _fx = gameObject.AddComponent<GameFx>();
            _fx.AddCameraEffects(_camera);
            BuildModel();
            BuildPlayer(view.transform);
            BuildView(view.transform);
            BuildCave();
            BuildSave();
            BuildScreen();
        }

        void BuildModel()
        {
            _ecs = new DigEcs(World.DefaultGameObjectInjectionWorld);
            _wallet = new Wallet(_ecs);
            _notice = new Notice();
            _timer = new AttackTimer();
            _inventory = new WeaponInventory(WeaponUpgrades.Roster(_weapons));
            _arsenal = new WeaponArsenal(_inventory);
            _shop = new UpgradeShop();
            _skills = new SkillSet(new SkillContext(_arsenal, _ecs, _fx), _inventory);
            _strikes = new StrikeComposer(_inventory, _arsenal, _skills);
        }

        void BuildPlayer(Transform camera)
        {
            var movement = new PlayerMovement(_ecs, GameData.Player.Move);
            _popups = new MoneyPopups();
            _sell = new SellStation(_ecs, _wallet, _popups, _fx);
            _vacuum = new VacuumController(_ecs, _vacuumProfile, _vacuumProfile.View, GameData.Vacuum, _fx);
            _weaponViews = new WeaponViews(camera, _inventory, _resources);
            _strikeRunner = new StrikeRunner(_ecs, _timer, _inventory, _skills, _strikes, movement, _camera, _fx, _notice,
                _weaponViews, new StrikeOutlineVisual(GameData.Visuals.StrikeOutline, _resources));
            _player = new Player(movement, new PlayerTools(_inventory, _strikeRunner, _vacuum));
        }

        void BuildView(Transform camera)
        {
            _vacuumModel = new VacuumView(camera, _vacuumProfile.View, _vacuumProfile.ViewPrefab);
            _rangeVisual = new RangeConeVisual(camera, _resources);
            _boxVisual = new BoxOutlineVisual(_ecs, _resources);
            _stand = new CrusherStandVisual(_resources);
            _hud = new DigHud(_wallet, _inventory, _vacuum, _skills);
            _skillGauges = new SkillGaugeHud(_skills, _inventory);
            _wheel = new WeaponWheel(_inventory);
            _menu = new UpgradeMenu(_shop, _arsenal, _vacuum, _inventory, _wallet, _fx);
        }

        void BuildCave()
        {
            _cave = new CaveManager(gameObject, _fx);
            _cave.ClueFound += OnClueFound;
            _cave.ClearedChanged += cleared => _centerHudHidden = cleared; // 결과 화면에서는 화면 가운데를 비운다
            ApplyStartRules();
        }

        // 저장

        void BuildSave()
        {
            // 적힌 순서대로 되돌린다
            _save = new SaveSession(_ecs, _autoSaveSeconds, _inventory, _arsenal, _vacuum, _wallet, _cave, _player.Movement, new ClueLimit(_shop, _cave));
            _cave.ProgressChanged += _save.Request;
            _cave.ClearedChanged += cleared => { if (cleared) SaveService.Delete(); }; // 탈출한 판은 이어 하지 않는다
        }

        void SaveNow()
        {
            if (_save != null && !_cave.IsCleared && !_screen.OnTitle) _save.Save();
        }

        // 메뉴

        void BuildScreen()
        {
            _screen.Resumed += ResumePlay;
            _screen.NewGameChosen += () =>
            {
                SaveService.Delete();
                _save.Postpone();
                RestartCave();
                ResumePlay();
            };
            _screen.SaveChosen += () =>
            {
                SaveNow();
                _notice.Show(StringTable.Get(TextKey.ScreenSaved), GameData.Messages.ShortTime);
                _screen.Close();
                ResumePlay();
            };
            _screen.TitleChosen += () =>
            {
                SaveNow();
                _screen.ShowTitle(true);
            };
            _screen.QuitChosen += Quit;

            DigCursor.Lock(false);
            _screen.ShowTitle(SaveService.Exists);
        }

        /// <summary>메뉴를 닫고 조작을 되돌린다. 닫는 클릭은 타격으로 이어지지 않는다.</summary>
        void ResumePlay()
        {
            DigCursor.Lock(true);
            _timer.Delay(GameData.Tool.InputResumeDelay);
        }

        static void Quit()
        {
    #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
    #else
            Application.Quit();
    #endif
        }

        /// <summary>
        /// 메뉴가 열려 있으면 시간을 멈춘다. 지형을 불러오거나 새로 만드는 중에는 물리 스텝이 돌아야 하므로 멈추지 않는다.
        /// </summary>
        void ApplyPause()
        {
            bool pause = _screen.IsOpen && _save != null && _save.IsPlaying && !_restartRequested;
            if (pause) Time.timeScale = 0f;
            else if (_paused) Time.timeScale = 1f;
            _paused = pause;
        }

        void OnApplicationQuit() => SaveNow();

        // 규칙

        /// <summary>새 판: 단서가 없는 상태의 업그레이드 상한을 건다.</summary>
        void ApplyStartRules()
        {
            _shop.SetClueCount(0);
        }

        /// <summary>단서를 얻으면 업그레이드 상한과 무기가 풀린다.</summary>
        void OnClueFound(int found)
        {
            _shop.SetClueCount(found);
            for (int slot = 0; slot < _inventory.Count; slot++)
            {
                WeaponProfile weapon = _inventory.Get(slot);
                if (weapon != null && found > 0 && weapon.UnlockClue == found) GrantWeapon(slot);
            }
        }

        /// <summary>무기를 가진 것으로 하고 바로 든다. 이미 가졌으면 아무것도 하지 않는다.</summary>
        void GrantWeapon(int slot)
        {
            WeaponProfile weapon = _inventory.Get(slot);
            if (!_inventory.Add(weapon)) return;

            _notice.Show(string.Format(StringTable.Get(TextKey.MessageAcquired), weapon.DisplayName), GameData.Messages.AcquiredTime);
            if (!ActionLocked) _inventory.Equip(slot);
        }

        /// <summary>동굴, 무기, 업그레이드, 돈을 처음으로 되돌린다. 지형은 다음 게임 갱신에서 다시 만든다.</summary>
        void RestartCave()
        {
            _cave.Restart();
            ApplyStartRules();
            _restartRequested = true;
        }

        void OnDestroy()
        {
            _skills?.ClearEffects();
            Time.timeScale = 1f; // 멈춤 도중에 꺼져도 시간이 느려진 채로 남지 않게 한다
            Time.maximumDeltaTime = _oldMaxDelta;
            QualitySettings.vSyncCount = _oldVSync;
            Application.targetFrameRate = _oldFrameRate;
            _player?.Dispose();
            _cave?.Dispose();
            _resources.Release();
            DigCursor.Lock(false);
        }

        // 프레임

        /// <summary>설정의 프레임 제한을 적용한다. 메뉴·백그라운드에서는 낮춘다.</summary>
        void ApplyFrameLimit()
        {
            bool idle = _screen.IsOpen || !Application.isFocused;
            GameSettings.ApplyFrameRate(idle ? GameData.Layout.GameMenu.IdleFrameLimit : 0);
        }

        void Update()
        {
            ApplyFrameLimit();
            TickGame();
            if (!_screen.IsOpen) TickCave();
            ApplyPause();
        }

        void TickGame()
        {
            _vacuum.Refresh();
            Keyboard key = Keyboard.current;
            Mouse mouse = Mouse.current;
            if (key == null || mouse == null || !_camera.IsAlive) return; // 카메라가 없으면(종료 중 등) 건너뛴다

            HandleEscape(key);
            bool relock = HandleCursor(mouse);
            if (!_screen.IsOpen) HandleMenuKeys(key, mouse);
            if (!_ecs.IsReady) return;

            _ecs.ApplyPhysics(GameData.TerrainRules.DebrisPhysics);
            if (!_menu.IsOpen && !_screen.IsOpen) TickMovement(key, mouse);
            else if (_screen.IsOpen) TickView();
            _player.Movement.SyncBody();

            VoxelCommand voxel = _ecs.Voxel.GetSingleton<VoxelCommand>();
            BoxCommand box = _ecs.Box.GetSingleton<BoxCommand>();
            if (_restartRequested)
            {
                _restartRequested = false;
                voxel.Rebuild = TerrainShape.Cave;
                box.DeleteAll = true;
                ResetRun();
            }

            bool canAct = !relock && !_screen.IsOpen && !_menu.IsOpen && !_wheel.IsOpen && DigCursor.Locked;
            TickTools(mouse, canAct, ref voxel);
            _sell.Update();
            if (!_screen.IsOpen) HandleWorldKeys(key, ref voxel, ref box);

            // 처음 화면에서는 불러오기만 하고, 시작하기 전의 상태를 저장하지 않는다
            if (!_cave.IsCleared && !(_screen.OnTitle && _save.IsPlaying)) _save.Tick(ref voxel);
            _ecs.Voxel.SetSingleton(voxel);
            _ecs.Box.SetSingleton(box);
        }

        /// <summary>조작을 든 도구에 전달하고, 타격과 청소기를 진행한다.</summary>
        void TickTools(Mouse mouse, bool canAct, ref VoxelCommand voxel)
        {
            ToolInput input = _player.ReadToolInput(mouse, canAct);
            _strikeRunner.BeginFrame();
            _vacuum.BeginFrame();
            _player.Tools.Use(input);

            TickSkills(input, voxel.Hit);
            _strikeRunner.PlayFeedback();
            _strikeRunner.Run(canAct, ref voxel);
            _vacuum.Update(_player.Movement.AimRay, _camera.Transform,
                ShowVacuumRange && _vacuumProfile.View.OutlineBoxesInRange && _inventory.VacuumEquipped);
        }

        /// <summary>
        /// 특수 기술의 시간 진행. 들고 있지 않은 무기의 기술(분노 게이지, 날아가는 검기)도 돌아야 해서 도구와 따로 부른다.
        /// 타격 멈춤은 기술 입력과 기술 진행 사이에 적용한다.
        /// </summary>
        void TickSkills(in ToolInput input, bool hitPending)
        {
            _skills.Update(new SkillInput(input.Enabled, input.PrimaryPressed, input.PrimaryHeld, input.SecondaryPressed, hitPending, _timer.Ready));
            _timer.UpdateHitStop();
            _skills.Advance();
        }

        void TickCave()
        {
            Keyboard key = Keyboard.current;
            if (key == null) return;

            Vector3 feet = _player.Movement.Feet;
            if (_cave.IsCleared)
            {
                if (key.rKey.wasPressedThisFrame) RestartCave();
            }
            else
            {
                _cave.Tick(feet);
                if (PerfOverlay.DebugMode && key.zKey.wasPressedThisFrame) _cave.DebugNextClue(feet);
                if (_player.InspectPressed(key)) _cave.Inspect(feet);
            }

            if (_player.InteractPressed(key)) _cave.Interact(feet, _wallet);
        }

        /// <summary>Esc: 업그레이드 창이 열려 있으면 닫고, 아니면 메뉴를 열거나 한 단계 돌아간다.</summary>
        void HandleEscape(Keyboard key)
        {
            if (!key.escapeKey.wasPressedThisFrame) return;

            if (_screen.IsOpen) _screen.Back();
            else if (_menu.IsOpen)
            {
                _menu.Toggle();
                _timer.Delay(GameData.Tool.InputResumeDelay);
            }
            else
            {
                DigCursor.Lock(false);
                _screen.ShowPause();
            }
        }

        /// <summary>창 밖에 다녀와 마우스가 풀렸으면 클릭으로 다시 잠근다. 다시 잠근 프레임이면 true (그 클릭은 때리지 않는다).</summary>
        bool HandleCursor(Mouse mouse)
        {
            if (!_screen.IsOpen && !_menu.IsOpen && !DigCursor.Locked && mouse.leftButton.wasPressedThisFrame)
            {
                DigCursor.Lock(true);
                _timer.Delay(GameData.Tool.InputResumeDelay);
                return true;
            }
            return false;
        }

        /// <summary>무기 휠, 업그레이드 메뉴, 장비 교체 키.</summary>
        void HandleMenuKeys(Keyboard key, Mouse mouse)
        {
            // 평타나 특수공격 중에는 무기 교체와 업그레이드 메뉴 열기가 막힌다. 메뉴 닫기는 언제든 된다.
            bool locked = ActionLocked;
            _wheel.Update(mouse, !_menu.IsOpen, locked);
            if (key.tabKey.wasPressedThisFrame && (_menu.IsOpen || !locked))
            {
                _menu.Toggle();
                if (!_menu.IsOpen) _timer.Delay(GameData.Tool.InputResumeDelay); // 닫는 클릭이 타격으로 이어지지 않게
            }
            if (PerfOverlay.DebugMode && key.cKey.wasPressedThisFrame) _vacuumDebug = !_vacuumDebug;
            _player.HandleEquipKeys(key, locked, _skills.Busy);
        }

        void TickMovement(Keyboard key, Mouse mouse)
        {
            if (!_ecs.TryGetGrid(out VoxelGrid grid)) return;

            if (grid.Shape != _stand.Shape) _stand.Build(grid.Shape);
            if (_player.Movement.SpawnIfRebuilt(grid)) _cave.ResetMap(_player.Movement.Feet);

            _player.Walk(key, mouse, grid, DigCursor.Locked && !_wheel.IsOpen, _skills.MoveMultiplier);
            _player.Movement.ApplyTo(_camera);
        }

        /// <summary>메뉴 뒤에서도 지형이 준비되면 플레이어를 놓고 카메라를 맞춘다.</summary>
        void TickView()
        {
            if (!_ecs.TryGetGrid(out VoxelGrid grid)) return;

            if (grid.Shape != _stand.Shape) _stand.Build(grid.Shape);
            if (_player.Movement.SpawnIfRebuilt(grid)) _cave.ResetMap(_player.Movement.Feet);
            _player.Movement.ApplyTo(_camera);
        }

        void HandleWorldKeys(Keyboard key, ref VoxelCommand voxel, ref BoxCommand box)
        {
            if (PerfOverlay.DebugMode && key.rKey.wasPressedThisFrame) box.DeleteAll = true; // 디버그용: 조각 모두 삭제
            if (PerfOverlay.DebugMode && key.f5Key.wasPressedThisFrame) DebugUnlockAll();    // 디버그용: 전체 강화와 무기 획득
            if (PerfOverlay.DebugMode && key.f8Key.wasPressedThisFrame) SaveNow();           // 디버그용: 지금 저장
            if (PerfOverlay.DebugMode && key.f9Key.wasPressedThisFrame)                      // 디버그용: 저장을 지우고 새 게임
            {
                SaveService.Delete();
                RestartCave();
            }
            if (PerfOverlay.DebugMode && key.vKey.wasPressedThisFrame) // 디버그용: 블록 조각 드랍 켜고 끄기
            {
                _noDrop = !_noDrop;
                _notice.Show(_noDrop ? StringTable.Get(TextKey.MessageDebugDropOff) : StringTable.Get(TextKey.MessageDebugDropOn), GameData.Messages.ShortTime);
            }

            voxel.NoDrop = _noDrop && PerfOverlay.DebugMode; // 디버그를 끄면 다시 떨어진다
            if (key.gKey.wasPressedThisFrame) // F는 단서 조사에 쓰므로 굳히기는 G
            {
                _freeze = !_freeze;
                if (!_freeze) box.WakeAll = true;
            }
            box.Freeze = _freeze;
        }

        // 화면

        void LateUpdate()
        {
            if (_camera == null || !_camera.IsAlive) return;

            _camera.ApplyFov();
            _cave.AdaptLighting();
            if (_vacuumModel == null) return;

            bool vacuum = _inventory.VacuumEquipped;
            _rangeVisual.Update(ShowVacuumRange && vacuum, _vacuum.HalfAngle, _vacuum.Range);
            _boxVisual.Update(ShowVacuumRange && _vacuumProfile.View.OutlineBoxesInRange && vacuum, _camera.Position);
            _weaponViews.Update(vacuum, _skills);
            _vacuumModel.Update(vacuum, _vacuum.AimDistance);
        }

        void OnGUI()
        {
            PixelUi.ApplyScale();
            DrawGameGui();
            if (!_screen.OnTitle) _cave.DrawGUI(_player.Movement.Feet, _player.Movement.Yaw, _wallet.Money, _strikes.Strength);
            _screen.Draw(_save != null && _save.IsPlaying);
        }

        void DrawGameGui()
        {
            if (_hud == null || !_camera.IsAlive || _screen.OnTitle) return;

            _hud.Draw(_strikeRunner.Aiming, _sell.Pouring, !_centerHudHidden);
            if (!_centerHudHidden)
            {
                _popups.Draw(_camera.Component);

                float x = PixelUi.ScreenWidth * 0.5f, y = PixelUi.ScreenHeight * 0.5f;
                if (_sell.Pouring) PixelUi.Toast(x, y - GameData.Messages.SellingOffsetY, string.Format(StringTable.Get(TextKey.MessageSelling), _wallet.Money), PixelUi.Accent);
                if (_notice.Visible) PixelUi.Toast(x, y - GameData.Layout.Widgets.NoticeOffsetY, _notice.Text, PixelUi.EdgeDefault);

                _skillGauges.Draw(_menu.IsOpen);
            }
            if (_wheel.IsOpen) _wheel.Draw();
            if (_menu.IsOpen) _menu.Draw();
        }

        void ResetRun()
        {
            _inventory.Reset();
            _arsenal.ResetLevels();
            _vacuum.ResetLevels();
            _vacuum.ClearCargo();
            _skills.Reset();
            _strikeRunner.Cancel();
            _wallet.Clear();
        }

        void DebugUnlockAll()
        {
            _shop.OpenAll(); // 다음 단서를 얻으면 상한을 다시 정한다
            _arsenal.MaxLevels();
            _vacuum.MaxLevels();
            _inventory.AddAll();
            _notice.Show(StringTable.Get(TextKey.MessageDebugUnlockAll), GameData.Messages.DebugTime);
        }

        // 에디터

    #if UNITY_EDITOR
        /// <summary>컴포넌트를 새로 붙이면 기본 에셋을 채운다.</summary>
        void Reset()
        {
            _weapons = new[]
            {
                Load<WeaponProfile>("Weapons/Fist"),
                Load<WeaponProfile>("Weapons/Hammer"),
                Load<WeaponProfile>("Weapons/Pickaxe"),
            };
            _vacuumProfile = Load<VacuumProfile>("Vacuums/VacuumBasic");
        }

        static T Load<T>(string name) where T : Object =>
            UnityEditor.AssetDatabase.LoadAssetAtPath<T>($"Assets/_Project/Data/{name}.asset");
    #endif
    }
}
