using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 분노 게이지: 조준선 오른쪽의 ) 모양. 바탕 그림 위에 채움 그림(한 장에 여러 칸인 시트)을 아래에서 위로 채운다.
    /// </summary>
    public sealed class RageGauge : SkillGauge
    {
        readonly RageSkill _rage;

        public RageGauge(RageSkill rage) => _rage = rage;

        public override void Draw(Vector2 center)
        {
            SkillHudRules rules = Rules;
            if (_rage.Active)
            {
                // 분노 중: 게이지가 떨리면서 줄어든다
                float now = Time.unscaledTime;
                float pulse = 0.5f + 0.5f * Mathf.Sin(now * rules.RagePulseSpeed);
                Color color = Color.Lerp(PixelUi.Bad, rules.RagePulseColor, pulse * rules.RagePulseAmount);
                var jitter = new Vector2(Mathf.Sin(now * rules.RageJitterSpeed.x), Mathf.Cos(now * rules.RageJitterSpeed.y)) * rules.RageJitter;
                DrawArc(rules, center + jitter, Mathf.Clamp01(_rage.TimeLeft / _rage.Duration), color);
            }
            else if (_rage.Combo >= rules.ComboShowFrom)
            {
                float fill = Mathf.Clamp01(_rage.Combo / _rage.Need);
                Color color = fill < rules.ComboMidAt ? rules.ComboLow : fill < rules.ComboHighAt ? rules.ComboMid : PixelUi.Bad;
                DrawArc(rules, center, fill, color);
            }
        }

        static void DrawArc(SkillHudRules rules, Vector2 center, float fill, Color tint)
        {
            if (rules.ArcTrack == null || rules.ArcFill == null) return;

            var rect = new Rect(center.x - rules.ArcSize * 0.5f, center.y - rules.ArcSize * 0.5f, rules.ArcSize, rules.ArcSize);
            Color old = GUI.color;
            GUI.color = Color.white;
            GUI.DrawTexture(rect, rules.ArcTrack);
            int frame = Mathf.Clamp(Mathf.RoundToInt(fill * (rules.ArcFrames - 1)), fill > 0f ? 1 : 0, rules.ArcFrames - 1);
            if (frame > 0)
            {
                float cell = 1f / rules.ArcColumns;
                var uv = new Rect(frame % rules.ArcColumns * cell, 1f - (frame / rules.ArcColumns + 1) * cell, cell, cell);
                GUI.color = tint;
                GUI.DrawTextureWithTexCoords(rect, rules.ArcFill, uv);
            }

            GUI.color = old;
        }
    }
}
