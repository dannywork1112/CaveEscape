using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 조준점 둘레의 원형 용량 게이지. 90%부터 빨갛게 깜빡인다.
    /// <see cref="CapacityLayout"/>의 그림(바탕 고리 한 장, 채움 호 시트)을 쓰고, 없으면 점으로 그린다.
    /// </summary>
    public sealed class CapacityGauge
    {
        public void Draw(float x, float y, float fill, bool pouring)
        {
            HudRules rules = GameData.Hud;
            bool nearFull = fill >= rules.NearFull;
            bool blink = nearFull && Mathf.Repeat(Time.unscaledTime * rules.GaugeBlinkSpeed, 1f) > 0.5f;
            Color filled = nearFull ? (blink ? rules.GaugeBlinkColor : PixelUi.Bad) : PixelUi.Info;

            CapacityLayout layout = GameData.Layout.Capacity;
            if (layout.Track != null && layout.Fill != null)
            {
                float Size = rules.GaugeSize; // 그림 한 변
                var rect = new Rect(x - Size * 0.5f, y - Size * 0.5f, Size, Size);
                Color old = GUI.color;
                GUI.color = Color.white;
                GUI.DrawTexture(rect, layout.Track);

                int frame = Mathf.Clamp(Mathf.RoundToInt(fill * (layout.Frames - 1)), fill > 0f ? 1 : 0, layout.Frames - 1);
                if (frame > 0)
                {
                    float cell = 1f / layout.Columns;
                    var uv = new Rect(frame % layout.Columns * cell, 1f - (frame / layout.Columns + 1) * cell, cell, cell);
                    GUI.color = filled;
                    GUI.DrawTextureWithTexCoords(rect, layout.Fill, uv);
                }

                GUI.color = old;
            }
            else DrawDots(x, y, fill, filled);

            if (fill >= 1f && !pouring)
                PixelUi.Toast(x, y + rules.FullToastOffsetY, StringTable.Get(TextKey.HudFullMessage), PixelUi.Bad, rules.FullFontSize);
        }

        /// <summary>PNG가 없을 때 쓰는 예전 방식(점으로 만든 고리)</summary>
        static void DrawDots(float x, float y, float fill, Color filled)
        {
            int Segments = GameData.Hud.DotCount;
            float Radius = GameData.Hud.DotRadius;
            CapacityLayout layout = GameData.Layout.Capacity;
            float size = layout.DotSize;

            int on = Mathf.CeilToInt(fill * Segments);
            for (int i = 0; i < Segments; i++)
            {
                float angle = i / (float)Segments * Mathf.PI * 2f;
                var dot = new Rect(x + Mathf.Sin(angle) * Radius - size * 0.5f, y - Mathf.Cos(angle) * Radius - size * 0.5f, size, size);
                PixelUi.Fill(PixelUi.Inflate(dot, layout.DotOutline), GameData.Theme.DotEdge);
                PixelUi.Fill(dot, i < on ? filled : GameData.Theme.DotEmpty);
            }
        }
    }
}
