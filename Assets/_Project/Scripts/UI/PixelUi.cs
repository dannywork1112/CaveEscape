using System.Collections.Generic;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 레트로 픽셀 느낌의 공용 화면(IMGUI) 그리기 도구. 모서리를 깎은 사각 창, 딱딱한 그림자, 칸으로 나뉜 막대, 키 모양 안내를 쓴다.
    /// 색은 <see cref="UiTheme"/>, 치수는 <see cref="UiLayout"/> 에셋에서 읽는다.
    /// </summary>
    public static class PixelUi
    {
        public static Color Ink => GameData.Theme.Ink;
        public static Color PanelFill => GameData.Theme.PanelFill;
        public static Color PanelLight => GameData.Theme.PanelLight;
        public static Color PanelDark => GameData.Theme.PanelDark;
        public static Color EdgeDefault => GameData.Theme.EdgeDefault;
        public static Color Text => GameData.Theme.Text;
        public static Color Dim => GameData.Theme.Dim;
        public static Color Accent => GameData.Theme.Accent;
        public static Color Good => GameData.Theme.Good;
        public static Color Bad => GameData.Theme.Bad;
        public static Color Info => GameData.Theme.Info;

        static GUIStyle _label;

        static UiTheme Theme => GameData.Theme;
        static WidgetMetrics Metrics => GameData.Layout.Widgets;

        // 해상도 대응: UI 치수는 기준 화면에서 정한 값이라, 화면 크기에 맞춰 통째로 키우거나 줄여 그린다

        public static float Scale
        {
            get
            {
                UiLayout layout = GameData.Layout;
                float fit = Mathf.Min(Screen.width / layout.ReferenceSize.x, Screen.height / layout.ReferenceSize.y);
                return Mathf.Max(layout.MinScale, fit);
            }
        }
        /// <summary>UI 좌표계의 화면 너비.</summary>
        public static float ScreenWidth => Screen.width / Scale;
        /// <summary>UI 좌표계의 화면 높이.</summary>
        public static float ScreenHeight => Screen.height / Scale;

        /// <summary>OnGUI를 시작할 때 부른다.</summary>
        public static void ApplyScale() => GUI.matrix = Matrix4x4.Scale(new Vector3(Scale, Scale, 1f));

        /// <summary>UI 좌표의 pivot을 중심으로 이후 그리기를 돌린다. GUIUtility.RotateAroundPivot은 확대와 함께 쓰면 위치가 어긋난다.</summary>
        public static void Rotate(float degrees, Vector2 pivot) =>
            GUI.matrix *= Matrix4x4.Translate(pivot) * Matrix4x4.Rotate(Quaternion.Euler(0f, 0f, degrees)) * Matrix4x4.Translate(-pivot);

        // 기본 도형

        static Rect Snap(Rect r) => new Rect(Mathf.Round(r.x), Mathf.Round(r.y), Mathf.Round(r.width), Mathf.Round(r.height));

        public static Rect Inflate(Rect r, float amount) =>
            new Rect(r.x - amount, r.y - amount, r.width + amount * 2f, r.height + amount * 2f);

        public static void Fill(Rect r, Color color)
        {
            Color old = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(Snap(r), Texture2D.whiteTexture);
            GUI.color = old;
        }

        // 네 모서리를 깎은 사각형
        static void Notched(Rect r, Color color)
        {
            float notch = Metrics.Notch;
            Fill(new Rect(r.x + notch, r.y, r.width - notch * 2f, r.height), color);
            Fill(new Rect(r.x, r.y + notch, r.width, r.height - notch * 2f), color);
        }

        /// <summary>테두리가 있는 칸. 안쪽 색과 테두리 색을 따로 정한다.</summary>
        public static void Box(Rect r, Color fill, Color edge)
        {
            Notched(r, Ink);
            Notched(Inflate(r, -Metrics.BoxBorder), edge);
            Notched(Inflate(r, -Metrics.BoxBorder * 2f), fill);
        }

        /// <summary>그림자가 있는 창.</summary>
        public static void Panel(Rect r, Color edge)
        {
            float offset = Metrics.PanelShadowOffset;
            Fill(new Rect(r.x + offset, r.y + offset, r.width, r.height), Theme.Shadow);
            Box(r, PanelFill, edge);
        }

        // 글자

        static GUIStyle Style(int size, TextAnchor anchor, bool wrap)
        {
            _label ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, richText = false, clipping = TextClipping.Overflow };
            _label.fontSize = size;
            _label.alignment = anchor;
            _label.wordWrap = wrap;
            return _label;
        }

        public static float Width(string text, int size)
        {
            GUIStyle style = Style(size, TextAnchor.UpperLeft, false);
            return style.CalcSize(new GUIContent(text)).x;
        }

        /// <summary>딱딱한 그림자가 붙은 글자.</summary>
        public static void Label(Rect r, string text, int size, Color color, TextAnchor anchor = TextAnchor.UpperLeft, bool wrap = false)
        {
            if (string.IsNullOrEmpty(text)) return;
            GUIStyle style = Style(size, anchor, wrap);
            r = Snap(r);

            style.normal.textColor = new Color(Ink.r, Ink.g, Ink.b, color.a * Metrics.TextShadowAlpha);
            float offset = Metrics.TextShadowOffset;
            GUI.Label(new Rect(r.x + offset, r.y + offset, r.width, r.height), text, style);
            style.normal.textColor = color;
            GUI.Label(r, text, style);
        }

        // 부품

        /// <summary>화면 가운데에 띄우는 짧은 안내.</summary>
        public static void Toast(float centerX, float y, string text, Color accent, int size = 0)
        {
            if (size <= 0) size = Metrics.ToastFontSize;
            Vector2 padding = Metrics.ToastPadding;
            float width = Width(text, size) + padding.x;
            var r = new Rect(centerX - width * 0.5f, y, width, size + padding.y);
            Panel(r, accent);
            Label(r, text, size, Text, TextAnchor.MiddleCenter);
        }

        /// <summary>칸으로 나뉜 막대. segments가 0이면 한 덩어리로 채운다.</summary>
        public static void Bar(Rect r, float t, Color fill, int segments = 0)
        {
            t = Mathf.Clamp01(t);
            Fill(r, Ink);
            WidgetMetrics metrics = Metrics;
            Rect inner = Inflate(r, -metrics.BarBorder);
            Fill(inner, Theme.BarBack);

            Color shine = Color.Lerp(fill, Color.white, Theme.BarShineMix);
            if (segments <= 0)
            {
                var bar = new Rect(inner.x, inner.y, inner.width * t, inner.height);
                Fill(bar, fill);
                Fill(new Rect(bar.x, bar.y, bar.width, metrics.BarShine), shine);
                return;
            }

            float step = inner.width / segments;
            int on = Mathf.CeilToInt(t * segments - 0.001f);
            for (int i = 0; i < on; i++)
            {
                var cell = new Rect(inner.x + i * step, inner.y, step - metrics.BarCellGap, inner.height);
                Fill(cell, fill);
                Fill(new Rect(cell.x, cell.y, cell.width, metrics.BarShine), shine);
            }
        }

        /// <summary>레벨 표시 칸. 채운 칸, 아직 못 여는 칸(상한 밖), 빈 칸을 구분한다.</summary>
        public static void Pips(Rect r, int level, int cap, int max, Color on)
        {
            if (max <= 0) return;
            WidgetMetrics metrics = Metrics;
            float gap = metrics.PipGap;
            float width = Mathf.Floor((r.width - gap * (max - 1)) / max);
            for (int i = 0; i < max; i++)
            {
                var cell = new Rect(r.x + i * (width + gap), r.y, width, r.height);
                Fill(Inflate(cell, metrics.PipBorder), Ink);
                Fill(cell, i < level ? on : i < cap ? Theme.PipLocked : Theme.PipEmpty);
                if (i < level) Fill(new Rect(cell.x, cell.y, cell.width, metrics.BarShine), Color.Lerp(on, Color.white, Theme.PipShineMix));
            }
        }

        /// <summary>누를 수 있는 단추. 눌렸으면 true.</summary>
        public static bool Button(Rect r, string label, bool enabled, Color accent, int size = 0, bool interactive = true)
        {
            if (size <= 0) size = Metrics.ButtonFontSize;
            bool hover = interactive && enabled && r.Contains(Event.current.mousePosition);
            Color fill = !enabled ? PanelDark : hover ? accent : PanelLight;
            Color edge = !enabled ? Theme.DisabledEdge : accent;
            Color text = !enabled ? Dim : hover ? Ink : accent;

            Box(r, fill, edge);
            if (text == Ink) Label(new Rect(r.x, r.y - Metrics.ButtonPressLift, r.width, r.height), label, size, text, TextAnchor.MiddleCenter);
            else Label(r, label, size, text, TextAnchor.MiddleCenter);

            return interactive && enabled && GUI.Button(r, GUIContent.none, GUIStyle.none);
        }

        /// <summary>키 모양 안내를 줄 바꿈하며 늘어놓는다. 그리지 않고 높이만 구할 수도 있다.</summary>
        public static float Keys(Rect area, List<(string key, string desc)> items, bool draw)
        {
            WidgetMetrics metrics = Metrics;
            int Size = metrics.KeyFontSize, capSize = Size - metrics.KeyCapFontShrink;
            float Row = metrics.KeyRowHeight, Gap = metrics.KeyGap, height = metrics.KeyCapHeight, descGap = metrics.KeyDescGap;
            float x = area.x, y = area.y;

            for (int i = 0; i < items.Count; i++)
            {
                float keyWidth = Mathf.Max(metrics.KeyCapMinWidth, Width(items[i].key, capSize) + metrics.KeyCapPadding);
                float descWidth = Width(items[i].desc, Size);
                float total = keyWidth + descGap + descWidth;
                if (x > area.x && x + total > area.xMax)
                {
                    x = area.x;
                    y += Row;
                }

                if (draw)
                {
                    var cap = new Rect(x, y, keyWidth, height);
                    Box(cap, PanelLight, EdgeDefault);
                    Label(cap, items[i].key, capSize, Accent, TextAnchor.MiddleCenter);
                    Label(new Rect(x + keyWidth + descGap, y, descWidth + metrics.KeyDescExtra, height), items[i].desc, Size, Text, TextAnchor.MiddleLeft);
                }
                x += total + Gap;
            }
            return y + Row - area.y;
        }
    }
}
