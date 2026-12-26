using UnityEngine;

namespace CaveEscape
{
    /// <summary>동굴 모드의 진행 칸, 안내 상자, 탈출 화면.</summary>
    public sealed class CaveHud
    {

        string _hint;
        float _hintUntil;

        /// <summary>안내 상자에 seconds초 동안 글을 띄운다.</summary>
        public void Hint(string text, float seconds)
        {
            _hint = text;
            _hintUntil = Time.unscaledTime + seconds;
        }

        /// <summary>위 가운데: 단서 진행 칸과 타격 강도</summary>
        public void DrawProgress(float cx, int found, float strength)
        {
            HudRules hud = GameData.Hud;
            var r = new Rect(cx - hud.ProgressPanelSize.x * 0.5f, hud.Margin, hud.ProgressPanelSize.x, hud.ProgressPanelSize.y);
            PixelUi.Panel(r, PixelUi.EdgeDefault);
            ProgressLayout layout = GameData.Layout.Progress;
            PixelUi.Label(layout.Title.In(r), string.Format(StringTable.Get(TextKey.StoryProgressTitle), found, CaveLayout.ClueCount), layout.Title.Size, PixelUi.Accent, TextAnchor.MiddleLeft);
            PixelUi.Label(layout.Strength.In(r), string.Format(StringTable.Get(TextKey.StoryStrengthLabel), strength), layout.Strength.Size, PixelUi.Text, TextAnchor.MiddleRight);
            PixelUi.Pips(LayoutMath.Place(r, layout.Pips), found, CaveLayout.ClueCount, CaveLayout.ClueCount, PixelUi.Good);
        }

        public void DrawHint(float cx)
        {
            if (Time.unscaledTime >= _hintUntil || string.IsNullOrEmpty(_hint)) return;

            HudRules hud = GameData.Hud;
            var box = new Rect(cx - hud.HintBoxSize.x * 0.5f, hud.Margin + hud.ProgressPanelSize.y + hud.HintGap, hud.HintBoxSize.x, hud.HintBoxSize.y); // 단서 진행 칸 바로 아래. 아래쪽은 키 안내가 가린다
            PixelUi.Panel(box, PixelUi.Accent);
            Vector2 pad = GameData.Layout.Progress.HintPadding;
            PixelUi.Label(new Rect(box.x + pad.x, box.y + pad.y, box.width - pad.x * 2f, box.height - pad.y * 2f), _hint, hud.HintFontSize, PixelUi.Text, TextAnchor.MiddleCenter, true);
        }

        public void DrawClear(float clearTime)
        {
            PixelUi.Fill(new Rect(0f, 0f, PixelUi.ScreenWidth, PixelUi.ScreenHeight), GameData.Hud.ClearBackdrop);

            float cx = PixelUi.ScreenWidth * 0.5f, cy = PixelUi.ScreenHeight * 0.5f;
            Vector2 size = GameData.Hud.ClearBoxSize;
            var box = new Rect(cx - size.x * 0.5f, cy - size.y * 0.5f, size.x, size.y);
            PixelUi.Panel(box, PixelUi.Accent);
            ClearLayout layout = GameData.Layout.Clear;
            PixelUi.Label(layout.Title.In(box), StringTable.Get(TextKey.StoryClearTitle), GameData.Hud.ClearTitleSize, PixelUi.Accent, TextAnchor.MiddleCenter);
            int minutes = (int)(clearTime / 60f), seconds = (int)(clearTime % 60f);
            PixelUi.Label(layout.Time.In(box), string.Format(StringTable.Get(TextKey.StoryClearTime), minutes, seconds), layout.Time.Size, PixelUi.Text, TextAnchor.MiddleCenter);
            var keys = new System.Collections.Generic.List<(string key, string desc)> { (StringTable.Get(TextKey.StoryRestartKey), StringTable.Get(TextKey.StoryRestartLabel)) };
            float keyWidth = PixelUi.Width(StringTable.Get(TextKey.StoryRestartLabel), GameData.Layout.Widgets.KeyFontSize) + layout.KeysPadding;
            PixelUi.Keys(new Rect(cx - keyWidth * 0.5f, box.y + layout.KeysTop, keyWidth + layout.KeysExtra, layout.KeysHeight), keys, true);
        }
    }
}
