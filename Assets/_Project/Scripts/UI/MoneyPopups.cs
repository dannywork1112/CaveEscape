using System.Collections.Generic;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>파는 동안 일정 간격마다 그동안 번 돈을 투입구 위에 띄운다.</summary>
    public sealed class MoneyPopups
    {
        readonly List<(long amount, float born, float x)> _popups = new();
        long _pending;
        float _next;

        public void Add(long earned, bool pouring)
        {
            _pending += System.Math.Max(0L, earned);
            if (_pending == 0 || (pouring && Time.unscaledTime < _next)) return;

            _next = Time.unscaledTime + GameData.Hud.PopupInterval;
            _popups.Add((_pending, Time.unscaledTime, Random.Range(-GameData.Hud.PopupSpread, GameData.Hud.PopupSpread)));
            _pending = 0;
        }

        public void Draw(Camera camera)
        {
            HudRules rules = GameData.Hud;
            PopupLayout layout = GameData.Layout.Popup;
            float Life = rules.PopupLife;
            _popups.RemoveAll(p => Time.unscaledTime - p.born > Life);
            if (_popups.Count == 0) return;

            Vector3 screen = camera.WorldToScreenPoint((Vector3)VoxelSell.Center + Vector3.up * layout.WorldLift);
            if (screen.z <= 0f) return;

            foreach (var popup in _popups)
            {
                float age = (Time.unscaledTime - popup.born) / Life;
                float size = Mathf.Min(1f, age * layout.GrowSpeed); // 톡 하고 커진다
                var rect = new Rect(screen.x / PixelUi.Scale + popup.x + layout.Area.x, PixelUi.ScreenHeight - screen.y / PixelUi.Scale + layout.Area.y - Mathf.Floor(age * layout.RiseSteps) * layout.RiseStep, layout.Area.width, layout.Area.height);
                Color color = PixelUi.Accent;
                color.a = 1f - Mathf.InverseLerp(layout.FadeFrom, 1f, age);
                PixelUi.Label(rect, string.Format(StringTable.Get(TextKey.HudPopupFormat), popup.amount), Mathf.RoundToInt(Mathf.Lerp(rules.PopupFontSize.x, rules.PopupFontSize.y, size)), color, TextAnchor.MiddleCenter);
            }
        }
    }
}
