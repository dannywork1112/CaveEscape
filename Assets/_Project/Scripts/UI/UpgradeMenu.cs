using UnityEngine;

namespace CaveEscape
{
    /// <summary>업그레이드 창. 왼쪽은 고른 무기의 강화 항목, 오른쪽은 청소기 능력치.</summary>
    public sealed class UpgradeMenu
    {
        readonly UpgradeShop _shop;
        readonly WeaponArsenal _arsenal;
        readonly VacuumController _vacuum;
        readonly WeaponInventory _inventory;
        readonly Wallet _wallet;
        readonly GameFx _fx;
        WeaponProfile _tab; // 보고 있는 무기

        public UpgradeMenu(UpgradeShop shop, WeaponArsenal arsenal, VacuumController vacuum, WeaponInventory inventory, Wallet wallet, GameFx fx)
        {
            _shop = shop;
            _arsenal = arsenal;
            _vacuum = vacuum;
            _inventory = inventory;
            _wallet = wallet;
            _fx = fx;
        }

        public bool IsOpen { get; private set; }

        public void Toggle()
        {
            IsOpen = !IsOpen;
            DigCursor.Lock(!IsOpen);
            if (!IsOpen) return;

            _tab = _inventory.Current; // 들고 있는 무기의 탭부터 연다
        }

        void Buy(IUpgradable target, int item)
        {
            if (_shop.TryBuy(target, item, _wallet)) _fx.Buy();
            else _fx.Deny();
        }

        public void Draw()
        {
            MenuRules rules = GameData.Menu;
            float RowHeight = rules.RowHeight, Column = rules.ColumnWidth, Gap = rules.ColumnGap, Pad = rules.Padding, Top = rules.HeaderHeight;
            float Width = Pad * 2f + Column * 2f + Gap;

            WeaponGrowth tabWeapon = _arsenal.Of(_tab);
            int weaponRows = 0, vacuumRows = _vacuum.Count;
            for (int i = 0; i < tabWeapon.Count; i++)
                if (_shop.Cap(tabWeapon, i) > 0) weaponRows++;

            float height = Top + Mathf.Max(weaponRows, vacuumRows) * RowHeight + rules.FooterHeight;
            var panel = new Rect((PixelUi.ScreenWidth - Width) * 0.5f, (PixelUi.ScreenHeight - height) * 0.5f, Width, height);

            PixelUi.Fill(new Rect(0f, 0f, PixelUi.ScreenWidth, PixelUi.ScreenHeight), rules.Backdrop);
            PixelUi.Panel(panel, PixelUi.Accent);
            MenuLayout layout = GameData.Layout.Menu;
            var inner = new Rect(panel.x + Pad, panel.y, Width - Pad * 2f, height);

            PixelUi.Label(layout.Title.In(inner), StringTable.Get(TextKey.MenuTitle), layout.Title.Size, PixelUi.Accent);
            PixelUi.Label(layout.Money.In(inner), string.Format(StringTable.Get(TextKey.MenuMoneyFormat), _wallet.Money), layout.Money.Size, PixelUi.Text, TextAnchor.UpperRight);
            PixelUi.Fill(LayoutMath.Place(inner, layout.Divider), PixelUi.EdgeDefault);

            // 얻은 무기만 탭으로 보인다. 청소기 능력치는 어느 탭에서나 올릴 수 있다.
            float tabX = panel.x + Pad;
            for (int w = 0; w < _inventory.Count; w++)
            {
                if (!_inventory.Owns(w)) continue;
                WeaponProfile weapon = _inventory.Get(w);
                string name = weapon.DisplayName;
                var tab = new Rect(tabX, panel.y + layout.TabTop, layout.TabSize.x, layout.TabSize.y);
                tabX += layout.TabSize.x + layout.TabGap;
                if (weapon == _tab)
                {
                    PixelUi.Box(tab, PixelUi.Accent, PixelUi.Text);
                    PixelUi.Label(tab, name, layout.TabFontSize, PixelUi.Text, TextAnchor.MiddleCenter);
                }
                else if (PixelUi.Button(tab, name, true, PixelUi.Accent)) _tab = weapon;
            }

            float right = panel.x + Pad + Column + Gap;
            var rightColumn = new Rect(right, panel.y, Column, height);
            PixelUi.Label(layout.Header.In(inner), string.Format(StringTable.Get(TextKey.MenuStrengthFormat), tabWeapon.Strength), layout.Header.Size, PixelUi.Dim);
            PixelUi.Label(layout.Header.In(rightColumn), StringTable.Get(TextKey.MenuVacuumHeader), layout.Header.Size, PixelUi.Dim);

            // 탭을 방금 바꿨을 수 있으므로 다시 찾는다
            tabWeapon = _arsenal.Of(_tab);
            int weaponLine = 0;
            for (int i = 0; i < tabWeapon.Count; i++)
            {
                if (_shop.Cap(tabWeapon, i) == 0) continue; // 아직 해금되지 않은 항목은 보이지 않는다
                var row = new Rect(panel.x + Pad, panel.y + Top + weaponLine++ * RowHeight, Column, RowHeight - layout.RowSpacing);
                DrawRow(row, tabWeapon, i, tabWeapon.Item(i));
            }

            for (int i = 0; i < _vacuum.Count; i++)
            {
                var row = new Rect(right, panel.y + Top + i * RowHeight, Column, RowHeight - layout.RowSpacing);
                DrawRow(row, _vacuum, i, null);
            }

            var close = new System.Collections.Generic.List<(string key, string desc)> { (StringTable.Get(TextKey.MenuCloseKey), StringTable.Get(TextKey.MenuCloseDesc)) };
            PixelUi.Keys(new Rect(inner.x + layout.CloseInset.x, panel.yMax - layout.CloseInset.y, layout.CloseSize.x, layout.CloseSize.y), close, true);
        }

        /// <summary>한 줄을 그린다. 무기 항목이 아니면 item은 null.</summary>
        void DrawRow(Rect row, IUpgradable target, int index, WeaponItem item)
        {
            MenuRules rules = GameData.Menu;
            UpgradeStat stat = target.Stat(index);
            int level = target.Level(index);
            int cap = _shop.Cap(target, index);
            bool max = level >= cap;
            PixelUi.Box(row, PixelUi.PanelDark, rules.RowEdge);

            MenuLayout layout = GameData.Layout.Menu;
            PixelUi.Label(layout.RowName.In(row), stat.Name, layout.RowName.Size, PixelUi.Text);
            PixelUi.Label(layout.RowLevel.In(row), string.Format(StringTable.Get(TextKey.MenuLevelFormat), level, stat.MaxLevel), layout.RowLevel.Size, PixelUi.Dim);
            Rect pips = LayoutMath.Place(row, layout.RowPips);
            pips.width = Mathf.Min(pips.width, stat.MaxLevel * layout.PipStep);
            PixelUi.Pips(pips, level, cap, stat.MaxLevel, PixelUi.Accent);

            // 지금 수치 → 다음 수치
            var text = new System.Text.StringBuilder();
            if (item != null)
            {
                text.Append(WeaponUpgrades.Value(item, level, item.Weapon));
                if (level < stat.MaxLevel) text.Append(" → ").Append(WeaponUpgrades.Value(item, level + 1, item.Weapon));
            }
            else
            {
                foreach (UpgradeEffect effect in stat.Effects)
                {
                    if (effect == null) continue;
                    if (text.Length > 0) text.Append("   ");
                    text.Append(UpgradeStat.Label(effect.Target)).Append(" ×").Append(stat.Multiplier(effect, level).ToString("0.00"));
                    if (!max) text.Append(" → ×").Append(stat.Multiplier(effect, level + 1).ToString("0.00"));
                }
            }

            PixelUi.Label(layout.RowValue.In(row), text.ToString(), layout.RowValue.Size, PixelUi.Info);

            int cost = stat.Cost(level);
            bool free = PerfOverlay.DebugMode;
            bool afford = free || _wallet.Money >= cost;
            string buttonText = !max ? (free ? StringTable.Get(TextKey.MenuFreeButton) : string.Format(StringTable.Get(TextKey.MenuBuyFormat), cost)) : level >= stat.MaxLevel ? StringTable.Get(TextKey.MenuMaxButton) : StringTable.Get(TextKey.MenuCapButton);
            if (PixelUi.Button(layout.RowButton.In(row), buttonText, !max && afford, afford ? PixelUi.Accent : PixelUi.Bad, layout.RowButton.Size)) Buy(target, index);
        }
    }
}
