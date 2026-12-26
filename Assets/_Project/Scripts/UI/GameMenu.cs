using System;
using System.Collections.Generic;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>처음 화면, 일시정지 메뉴, 설정 창. 무엇을 할지는 이벤트로 알린다.</summary>
    public sealed class GameMenu
    {
        enum Page { Closed, Title, Pause }

        readonly Dropdown _dropdown = new();
        Page _page = Page.Closed;
        bool _settings, _confirmNew, _hasProgress;

        public bool IsOpen => _page != Page.Closed;
        public bool OnTitle => _page == Page.Title;

        public event Action Resumed, NewGameChosen, SaveChosen, TitleChosen, QuitChosen;

        static GameMenuLayout Layout => GameData.Layout.GameMenu;

        /// <summary>hasProgress면 이어하기를 보여 주고, 새 게임은 한 번 더 확인한다.</summary>
        public void ShowTitle(bool hasProgress)
        {
            _hasProgress = hasProgress;
            Open(Page.Title);
        }

        public void ShowPause() => Open(Page.Pause);

        public void Close()
        {
            _page = Page.Closed;
            _dropdown.Close();
        }

        /// <summary>Esc: 설정이면 메뉴로, 일시정지면 게임으로 돌아간다.</summary>
        public void Back()
        {
            if (_dropdown.IsOpen) _dropdown.Close();
            else if (_settings) _settings = false;
            else if (_page == Page.Pause) Resume();
        }

        void Open(Page page)
        {
            _page = page;
            _settings = _confirmNew = false;
            _dropdown.Close();
        }

        void Resume()
        {
            Close();
            Resumed?.Invoke();
        }

        /// <summary>ready가 false면 불러오는 중이라 진행에 손대는 단추를 잠근다.</summary>
        public void Draw(bool ready)
        {
            if (!IsOpen) return;

            int rows = _settings ? 5 : OnTitle ? (_hasProgress ? 4 : 3) : 5;
            float height = Layout.TitleHeight + rows * (Layout.ButtonHeight + Layout.ButtonGap) + Layout.Padding * 2f;
            var panel = new Rect((PixelUi.ScreenWidth - Layout.Width) * 0.5f, (PixelUi.ScreenHeight - height) * 0.5f, Layout.Width, height);

            PixelUi.Fill(new Rect(0f, 0f, PixelUi.ScreenWidth, PixelUi.ScreenHeight), OnTitle ? Layout.TitleBackdrop : GameData.Menu.Backdrop);
            PixelUi.Panel(panel, PixelUi.Accent);

            string title = _settings ? TextKey.ScreenSettings : OnTitle ? TextKey.ScreenTitle : TextKey.ScreenPause;
            var row = new Rect(panel.x + Layout.Padding, panel.y + Layout.Padding, panel.width - Layout.Padding * 2f, Layout.TitleHeight);
            PixelUi.Label(row, StringTable.Get(title), Layout.TitleFontSize, PixelUi.Accent, TextAnchor.UpperCenter);
            row.y += Layout.TitleHeight;
            row.height = Layout.ButtonHeight;

            if (_settings) DrawSettings(ref row);
            else if (OnTitle) DrawTitle(ref row, ready);
            else DrawPause(ref row, ready);
        }

        bool Button(ref Rect row, string text, bool enabled = true)
        {
            bool pressed = PixelUi.Button(row, text, enabled, PixelUi.Accent, Layout.ButtonFontSize);
            row.y += Layout.ButtonHeight + Layout.ButtonGap;
            return pressed;
        }

        void DrawTitle(ref Rect row, bool ready)
        {
            if (_hasProgress && Button(ref row, StringTable.Get(TextKey.ScreenContinue), ready)) Resume();

            string newGame = StringTable.Get(_confirmNew ? TextKey.ScreenNewGameConfirm : _hasProgress ? TextKey.ScreenNewGame : TextKey.ScreenStart);
            if (Button(ref row, newGame, ready))
            {
                if (_hasProgress && !_confirmNew) _confirmNew = true;
                else
                {
                    Close();
                    NewGameChosen?.Invoke();
                }
            }

            if (Button(ref row, StringTable.Get(TextKey.ScreenSettings))) _settings = true;
            if (Button(ref row, StringTable.Get(TextKey.ScreenQuit))) QuitChosen?.Invoke();
        }

        void DrawPause(ref Rect row, bool ready)
        {
            if (Button(ref row, StringTable.Get(TextKey.ScreenResume))) Resume();
            if (Button(ref row, StringTable.Get(TextKey.ScreenSave), ready)) SaveChosen?.Invoke();
            if (Button(ref row, StringTable.Get(TextKey.ScreenSettings))) _settings = true;
            if (Button(ref row, StringTable.Get(TextKey.ScreenToTitle), ready)) TitleChosen?.Invoke();
            if (Button(ref row, StringTable.Get(TextKey.ScreenQuit))) QuitChosen?.Invoke();
        }

        void DrawSettings(ref Rect row)
        {
            Select(ref row, "resolution", string.Format(StringTable.Get(TextKey.ScreenResolutionFormat), Screen.width, Screen.height), true,
                FillResolutions, i => GameSettings.SetResolution(GameSettings.Resolutions(Layout.MinResolutionHeight)[i]));

            Select(ref row, "window", string.Format(StringTable.Get(TextKey.ScreenWindowFormat), ModeName(Screen.fullScreenMode)), true,
                FillWindowModes, i => GameSettings.SetWindowMode(GameSettings.WindowModes[i]));

            // 수직동기화를 켜면 프레임 제한은 쓰이지 않는다
            Select(ref row, "limit", string.Format(StringTable.Get(TextKey.ScreenFrameLimitFormat), LimitName(GameSettings.FrameLimit)), !GameSettings.VSync,
                FillFrameLimits, i => GameSettings.FrameLimit = Layout.FrameLimits[i]);

            string vsync = StringTable.Get(GameSettings.VSync ? TextKey.ScreenOn : TextKey.ScreenOff);
            if (Button(ref row, string.Format(StringTable.Get(TextKey.ScreenVSyncFormat), vsync), !_dropdown.IsOpen)) GameSettings.VSync = !GameSettings.VSync;

            if (Button(ref row, StringTable.Get(TextKey.ScreenBack), !_dropdown.IsOpen)) _settings = false;

            _dropdown.DrawList(Layout.OptionHeight, Layout.OptionFontSize);
        }

        void Select(ref Rect row, string id, string text, bool enabled, Func<List<string>, int> fill, Action<int> choose)
        {
            _dropdown.Field(row, id, text, enabled, Layout.ButtonFontSize, fill, choose);
            row.y += Layout.ButtonHeight + Layout.ButtonGap;
        }

        static int FillResolutions(List<string> options)
        {
            var current = new Vector2Int(Screen.width, Screen.height);
            List<Vector2Int> sizes = GameSettings.Resolutions(Layout.MinResolutionHeight);
            foreach (Vector2Int size in sizes) options.Add($"{size.x} × {size.y}");
            return sizes.IndexOf(current);
        }

        static int FillWindowModes(List<string> options)
        {
            foreach (FullScreenMode mode in GameSettings.WindowModes) options.Add(ModeName(mode));
            return Array.IndexOf(GameSettings.WindowModes, Screen.fullScreenMode);
        }

        static int FillFrameLimits(List<string> options)
        {
            foreach (int limit in Layout.FrameLimits) options.Add(LimitName(limit));
            return Array.IndexOf(Layout.FrameLimits, GameSettings.FrameLimit);
        }

        static string ModeName(FullScreenMode mode) => StringTable.Get(mode switch
        {
            FullScreenMode.Windowed => TextKey.ScreenWindowed,
            FullScreenMode.ExclusiveFullScreen => TextKey.ScreenFullscreen,
            _ => TextKey.ScreenBorderless,
        });

        static string LimitName(int limit) => limit switch
        {
            GameSettings.MonitorRate => StringTable.Get(TextKey.ScreenLimitMonitor),
            GameSettings.Unlimited => StringTable.Get(TextKey.ScreenLimitNone),
            _ => limit.ToString(),
        };
    }
}
