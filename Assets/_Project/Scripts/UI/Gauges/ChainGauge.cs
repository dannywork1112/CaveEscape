using UnityEngine;

namespace CaveEscape
{
    /// <summary>연쇄 채굴의 남은 시간: 조준선 아래의 막대와 글자. 끝나기 직전에는 깜빡인다.</summary>
    public sealed class ChainGauge : SkillGauge
    {
        readonly ChainMiningSkill _chain;

        public ChainGauge(ChainMiningSkill chain) => _chain = chain;

        public override void Draw(Vector2 center)
        {
            if (!_chain.Active) return;

            ChainBuffLook look = GameData.ChainLook;
            SkillHudRules rules = GameData.SkillHud;
            var bar = new Rect(center.x - look.BarWidth * 0.5f, center.y + look.BarOffsetY, look.BarWidth, look.BarHeight);
            bool blink = _chain.TimeLeft < look.WarnTime && Mathf.Sin(Time.unscaledTime * look.BlinkSpeed) > 0f;
            Color color = blink ? PixelUi.Bad : look.Color;
            PixelUi.Bar(bar, _chain.Remaining, color);
            float line = look.BarFontSize + rules.ChainLabelPadding;
            PixelUi.Label(new Rect(bar.x, bar.y - line - rules.ChainLabelGap, bar.width, line),
                string.Format(StringTable.Get(TextKey.SkillHudChainLabel), _chain.TimeLeft), look.BarFontSize, color, TextAnchor.MiddleCenter);
        }
    }
}
