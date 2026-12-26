using UnityEngine;

namespace CaveEscape
{
    /// <summary>화면 위에 그리는 번쩍임, 충격파 고리, 충전 테두리, 속도선.</summary>
    public sealed class ScreenOverlay
    {
        readonly ScreenTextures _textures;
        float _flash;
        Color _flashColor = Color.white;
        float _ringT = 1f;
        Vector2 _ringPos;
        Color _ringColor = Color.white;
        float _speedSeed, _speedSeedAt;

        public ScreenOverlay(RuntimeResources resources) => _textures = new ScreenTextures(resources);

        public void Flash(Color color, float alpha)
        {
            if (alpha >= _flash) _flashColor = color;
            _flash = Mathf.Max(_flash, alpha);
        }

        public void Ring(Vector3 world, Color color)
        {
            Camera cam = Camera.main;
            Vector2 screen = new Vector2(PixelUi.ScreenWidth * 0.5f, PixelUi.ScreenHeight * 0.5f);
            if (cam != null)
            {
                Vector3 p = cam.WorldToScreenPoint(world);
                if (p.z > 0f) screen = new Vector2(p.x / PixelUi.Scale, PixelUi.ScreenHeight - p.y / PixelUi.Scale);
            }
            _ringPos = screen;
            _ringColor = color;
            _ringT = 0f;
        }

        public void Update(float dt)
        {
            _flash *= Mathf.Exp(-dt * GameData.ScreenFx.FlashDecay);
            _ringT += dt / GameData.ScreenFx.RingTime;
        }

        /// <summary>OnGUI의 Repaint에서 부른다.</summary>
        public void Draw(FxMood mood)
        {
            ScreenFxRules r = GameData.ScreenFx;
            GUI.depth = 100; // 다른 UI보다 뒤에 그린다
            var full = new Rect(0f, 0f, PixelUi.ScreenWidth, PixelUi.ScreenHeight);
            float pulse = r.PulseBase + r.PulseSwing * Mathf.Sin(Time.unscaledTime * (mood.Super ? r.SuperTint.PulseSpeed : r.StrongTint.PulseSpeed));

            float gold = mood.Charge * (mood.Super ? r.SuperTint.Alpha : r.StrongTint.Alpha) * pulse;
            if (gold > 0.01f)
            {
                Color tint = mood.Super ? r.SuperTint.Color : r.StrongTint.Color;
                GUI.color = new Color(tint.r, tint.g, tint.b, Mathf.Clamp01(gold));
                GUI.DrawTexture(full, _textures.Edge);
            }

            // 난타: 화면 중심에서 바깥으로 흐르는 속도선 (레이싱 게임에서 빨리 달릴 때처럼)
            if (mood.Flurry > 0.01f)
            {
                float now = Time.unscaledTime;
                if (now - _speedSeedAt > r.SpeedLineInterval)
                {
                    _speedSeedAt = now;
                    _speedSeed = Random.Range(0f, 360f);
                }
                Vector2 c = new Vector2(PixelUi.ScreenWidth * 0.5f, PixelUi.ScreenHeight * 0.5f);
                float diag = Mathf.Sqrt(PixelUi.ScreenWidth * PixelUi.ScreenWidth + PixelUi.ScreenHeight * PixelUi.ScreenHeight);
                for (int layer = 0; layer < 2; layer++)
                {
                    Matrix4x4 saved = GUI.matrix;
                    PixelUi.Rotate(_speedSeed + layer * r.SpeedLineAngle, c);
                    float size = diag * (r.SpeedLineScale + r.SpeedLineLayerScale * layer + r.SpeedLineWobble * Mathf.Sin(now * r.SpeedLineWobbleSpeed + layer));
                    GUI.color = new Color(1f, 1f, 1f, mood.Flurry * (layer == 0 ? r.SpeedLineAlpha.x : r.SpeedLineAlpha.y));
                    GUI.DrawTexture(new Rect(c.x - size * 0.5f, c.y - size * 0.5f, size, size), _textures.Speed);
                    GUI.matrix = saved;
                }
            }

            if (_ringT < 1f)
            {
                float k = 1f - Mathf.Pow(1f - _ringT, r.RingEasePower);
                float size = Mathf.Lerp(r.RingScale.x, r.RingScale.y, k) * PixelUi.ScreenHeight;
                GUI.color = new Color(_ringColor.r, _ringColor.g, _ringColor.b, Mathf.Pow(1f - _ringT, r.RingFade) * r.RingAlpha);
                GUI.DrawTexture(new Rect(_ringPos.x - size * 0.5f, _ringPos.y - size * 0.5f, size, size), _textures.Ring);
            }

            if (_flash > 0.01f)
            {
                GUI.color = new Color(_flashColor.r, _flashColor.g, _flashColor.b, Mathf.Clamp01(_flash));
                GUI.DrawTexture(full, Texture2D.whiteTexture);
            }

            GUI.color = Color.white;
        }
    }
}
