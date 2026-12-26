using System.Collections.Generic;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>항상 보이는 화면 표시: 조준점, 상태판, 조작 안내, 용량 게이지.</summary>
    public sealed class DigHud
    {
        readonly Wallet _wallet;
        readonly WeaponInventory _inventory;
        readonly VacuumController _vacuum;
        readonly SkillSet _skills;
        readonly CapacityGauge _gauge = new();
        readonly List<(string key, string desc)> _keyHints = new();

        public DigHud(Wallet wallet, WeaponInventory inventory, VacuumController vacuum, SkillSet skills)
        {
            _wallet = wallet;
            _inventory = inventory;
            _vacuum = vacuum;
            _skills = skills;
        }

        static HudRules Rules => GameData.Hud;

        string WeaponName => _inventory.Current != null ? _inventory.Current.DisplayName : "";

        /// <summary>aiming이면 조준점을 노랗게 그린다. center가 false면 조준점과 용량 게이지를 그리지 않는다.</summary>
        public void Draw(bool aiming, bool pouring, bool center)
        {
            DrawStatusPanel();
            DrawKeyHints();

            if (!center) return;
            float x = PixelUi.ScreenWidth * 0.5f, y = PixelUi.ScreenHeight * 0.5f;
            DrawCrosshair(x, y, aiming);
            _gauge.Draw(x, y, _vacuum.Fill, pouring);
        }

        static void DrawCrosshair(float x, float y, bool aiming)
        {
            Color color = aiming ? PixelUi.Accent : PixelUi.Text;
            CrosshairLayout layout = GameData.Layout.Crosshair;
            var center = new Vector2(x, y);
            foreach (Rect part in layout.Parts) PixelUi.Fill(PixelUi.Inflate(new Rect(center + part.position, part.size), layout.Outline), PixelUi.Ink);
            foreach (Rect part in layout.Parts) PixelUi.Fill(new Rect(center + part.position, part.size), color);
        }

        /// <summary>왼쪽 위: 수익, 적재량, 든 무기</summary>
        void DrawStatusPanel()
        {
            HudRules rules = Rules;
            var r = new Rect(rules.Margin, rules.Margin, rules.StatusPanelSize.x, rules.StatusPanelSize.y);
            PixelUi.Panel(r, PixelUi.EdgeDefault);

            StatusLayout layout = GameData.Layout.Status;
            Write(layout.MoneyLabel, r, StringTable.Get(TextKey.HudMoneyLabel), PixelUi.Dim, TextAnchor.MiddleLeft);
            Write(layout.MoneyValue, r, string.Format(StringTable.Get(TextKey.HudMoneyFormat), _wallet.Money), PixelUi.Accent, TextAnchor.MiddleRight);

            float fill = _vacuum.Fill;
            bool nearFull = fill >= rules.NearFull;
            Write(layout.LoadLabel, r, StringTable.Get(TextKey.HudLoadLabel), PixelUi.Dim, TextAnchor.MiddleLeft);
            PixelUi.Bar(LayoutMath.Place(r, layout.LoadBar), fill, nearFull ? PixelUi.Bad : PixelUi.Info, rules.LoadSegments);
            Write(layout.LoadValue, r, string.Format(StringTable.Get(TextKey.HudLoadFormat), _vacuum.Stored, _vacuum.Capacity), PixelUi.Text, TextAnchor.MiddleRight);

            string weapon = _inventory.VacuumEquipped ? StringTable.Get(TextKey.HudVacuumName) : WeaponName;
            Write(layout.WeaponLabel, r, StringTable.Get(TextKey.HudWeaponLabel), PixelUi.Dim, TextAnchor.MiddleLeft);
            Write(layout.WeaponValue, r, weapon, PixelUi.Text, TextAnchor.MiddleLeft);
        }

        static void Write(TextSlot slot, Rect parent, string text, Color color, TextAnchor anchor) =>
            PixelUi.Label(slot.In(parent), text, slot.Size, color, anchor);

        /// <summary>왼쪽 아래: 조작 안내</summary>
        void DrawKeyHints()
        {
            bool vacuum = _inventory.VacuumEquipped;
            _keyHints.Clear();
            HudRules rules = Rules;
            bool charge = _skills.Selected != null && _skills.Selected.TakesPrimary;
            _keyHints.Add((StringTable.Get(TextKey.HudWeaponKey), string.Format(StringTable.Get(TextKey.HudWeaponKeyFormat), WeaponName)));
            _keyHints.Add((StringTable.Get(TextKey.HudVacuumKey), StringTable.Get(TextKey.HudVacuumName)));
            _keyHints.Add((StringTable.Get(TextKey.HudWheelKey), StringTable.Get(TextKey.HudWheelDesc)));
            _keyHints.Add((StringTable.Get(TextKey.HudMenuKey), StringTable.Get(TextKey.HudMenuDesc)));
            _keyHints.Add((StringTable.Get(TextKey.HudAttackKey), vacuum ? StringTable.Get(TextKey.HudSuckDesc) : charge ? StringTable.Get(TextKey.HudChargeAttackDesc) : StringTable.Get(TextKey.HudAttackDesc)));
            if (vacuum) _keyHints.Add((StringTable.Get(TextKey.HudAltKey), StringTable.Get(TextKey.HudBlowDesc)));
            _keyHints.Add((StringTable.Get(TextKey.HudMoveKey), StringTable.Get(TextKey.HudMoveDesc))); _keyHints.Add((StringTable.Get(TextKey.HudRunKey), StringTable.Get(TextKey.HudRunDesc)));
            _keyHints.Add((StringTable.Get(TextKey.HudCursorKey), StringTable.Get(TextKey.HudCursorDesc)));

            string special = vacuum ? "" : _skills.Status();
            bool hasSpecial = !string.IsNullOrEmpty(special);

            KeyPanelLayout layout = GameData.Layout.KeyPanel;
            float width = Mathf.Min(PixelUi.ScreenWidth - rules.Margin * 2f, rules.KeyPanelMaxWidth);
            float inner = width - layout.Padding * 2f;
            float keysHeight = PixelUi.Keys(new Rect(0f, 0f, inner, 0f), _keyHints, false);
            float height = keysHeight + layout.BaseHeight + (hasSpecial ? layout.SpecialRow : 0f);
            var panel = new Rect(rules.Margin, PixelUi.ScreenHeight - height - rules.Margin, width, height);
            PixelUi.Panel(panel, PixelUi.EdgeDefault);

            float x = panel.x + layout.Padding, y = panel.y + layout.TopPadding;
            if (hasSpecial)
            {
                PixelUi.Label(new Rect(x, y, inner, layout.SpecialHeight), special, layout.SpecialSize, PixelUi.Accent, TextAnchor.MiddleLeft);
                y += layout.SpecialRow;
            }
            PixelUi.Keys(new Rect(x, y, inner, 0f), _keyHints, true);
            PixelUi.Label(new Rect(x, panel.yMax - layout.GuideBottom, inner, layout.GuideHeight), StringTable.Get(TextKey.HudSellGuide), layout.GuideSize, PixelUi.Dim, TextAnchor.MiddleLeft);
        }
    }
}
