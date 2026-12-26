using UnityEngine;

namespace CaveEscape
{
    /// <summary>해머 충전 막대. 강타와 초강타가 되는 지점을 눈금으로 보인다.</summary>
    public sealed class ChargeGauge : SkillGauge
    {
        readonly ChargeSkill _charge;

        public ChargeGauge(ChargeSkill charge) => _charge = charge;

        public override void Draw(Vector2 center)
        {
            if (!_charge.IsCharging) return;

            SkillHudRules rules = Rules;
            float width = rules.ChargeBarSize.x, height = rules.ChargeBarSize.y;
            var bar = new Rect(center.x - width * 0.5f, center.y + rules.BarOffsetY, width, height);
            float limit = _charge.Limit;
            int stage = _charge.Stage;
            Color color = stage == 0 ? PixelUi.Info : stage == 1 ? PixelUi.Accent : PixelUi.Bad;
            float shake = stage >= 2 ? Mathf.Sin(Time.unscaledTime * rules.ChargeShakeSpeed) * rules.ChargeShake : 0f;
            var shaken = new Rect(bar.x + shake, bar.y, width, height);

            PixelUi.Bar(shaken, _charge.ChargeTime / limit, color);
            if (_charge.Bonus.Strong) DrawMark(rules, shaken, _charge.StrongTime / limit);
            if (_charge.Bonus.Super) DrawMark(rules, shaken, _charge.SuperTime / limit);

            float scale = _charge.CurrentScale;
            var label = new Rect(bar.x, bar.y - rules.ChargeLabelOffset, width, rules.ChargeLabelHeight);
            PixelUi.Label(label, $"{_charge.StageName(stage)}  x{scale:0.00}", rules.ChargeFontSize, color, TextAnchor.MiddleCenter);
        }

        static void DrawMark(SkillHudRules rules, Rect bar, float at) =>
            PixelUi.Fill(new Rect(bar.x + bar.width * at - (rules.ChargeMarkWidth - 1f) * 0.5f, bar.y - rules.ChargeMarkOvershoot,
                rules.ChargeMarkWidth, bar.height + rules.ChargeMarkOvershoot * 2f), PixelUi.Text);
    }
}
