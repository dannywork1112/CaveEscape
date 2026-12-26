using UnityEngine;

namespace CaveEscape
{
    /// <summary>검기의 남은 시간: 조준선 아래의 막대와 글자. 배치와 색은 연쇄 채굴 게이지와 같다.</summary>
    public sealed class SwordWaveGauge : SkillGauge
    {
        readonly SwordWaveSkill _wave;

        public SwordWaveGauge(SwordWaveSkill wave) => _wave = wave;

        public override void Draw(Vector2 center)
        {
            if (!_wave.Active) return;

            ChainBuffLook look = GameData.ChainLook;
            SkillHudRules rules = GameData.SkillHud;
            var bar = new Rect(center.x - look.BarWidth * 0.5f, center.y + look.BarOffsetY, look.BarWidth, look.BarHeight);
            bool blink = _wave.TimeLeft < look.WarnTime && Mathf.Sin(Time.unscaledTime * look.BlinkSpeed) > 0f;
            Color color = blink ? PixelUi.Bad : look.Color;
            PixelUi.Bar(bar, _wave.Remaining, color);
            float line = look.BarFontSize + rules.ChainLabelPadding;
            PixelUi.Label(new Rect(bar.x, bar.y - line - rules.ChainLabelGap, bar.width, line),
                string.Format(_wave.GaugeText, _wave.TimeLeft), look.BarFontSize, color, TextAnchor.MiddleCenter);
        }
    }
}
