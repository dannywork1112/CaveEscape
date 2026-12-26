using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CaveEscape
{
    /// <summary>
    /// 무기 선택 휠. 휠 클릭을 누르고 있는 동안 원형 메뉴가 뜨고, 마우스를 움직인 방향의 칸이 골라진다.
    /// 거의 움직이지 않고 떼면 취소된다. 휠을 굴리면 앞뒤 무기로 바로 바뀐다. 칸은 가진 무기만 있다.
    /// </summary>
    public sealed class WeaponWheel
    {
        static MenuRules Rules => GameData.Menu;

        readonly WeaponInventory _inventory;
        readonly List<int> _slots = new(); // 칸 번호 → 무기 번호
        Vector2 _cursor;                   // 가상 커서 (오른쪽 +x, 위쪽 +y)

        public WeaponWheel(WeaponInventory inventory) => _inventory = inventory;

        public bool IsOpen { get; private set; }

        public void Update(Mouse mouse, bool enabled, bool locked)
        {
            bool canUse = enabled && DigCursor.Locked;
            if (IsOpen)
            {
                if (!canUse) { IsOpen = false; return; }
                _cursor += mouse.delta.ReadValue() * Rules.WheelSensitivity;
                if (_cursor.magnitude > Rules.WheelCursorRadius) _cursor = _cursor.normalized * Rules.WheelCursorRadius;
                if (mouse.middleButton.wasReleasedThisFrame)
                {
                    IsOpen = false;
                    int selected = Selection();
                    if (selected >= 0 && !locked) EquipEntry(selected);
                }
                return;
            }

            if (!canUse || locked) return; // 공격 중에는 열리지도, 바뀌지도 않는다
            if (mouse.middleButton.wasPressedThisFrame)
            {
                IsOpen = true;
                _cursor = Vector2.zero;
                return;
            }

            float scroll = mouse.scroll.ReadValue().y;
            int entries = EntryCount();
            if (scroll != 0f && entries > 0 && !_inventory.VacuumEquipped) // 청소기를 든 채로 굴려도 무기로 바뀌지 않는다
                EquipEntry((CurrentEntry() + (scroll > 0f ? -1 : 1) + entries) % entries);
        }

        int EntryCount()
        {
            _slots.Clear();
            for (int i = 0; i < _inventory.Count; i++)
                if (_inventory.Owns(i)) _slots.Add(i);
            return _slots.Count;
        }

        /// <summary>지금 든 무기의 칸 번호. 청소기를 들고 있으면 -1</summary>
        int CurrentEntry()
        {
            if (_inventory.VacuumEquipped) return -1;
            EntryCount();
            return _slots.IndexOf(_inventory.Slot);
        }

        void EquipEntry(int entry)
        {
            EntryCount();
            if (entry >= 0 && entry < _slots.Count) _inventory.Equip(_slots[entry]);
        }

        int Selection()
        {
            int count = EntryCount();
            if (count == 0 || _cursor.magnitude < Rules.WheelDeadZone) return -1;
            float angle = Mathf.Atan2(_cursor.x, _cursor.y) * Mathf.Rad2Deg; // 위쪽 0도, 시계 방향
            if (angle < 0f) angle += 360f;
            return Mathf.RoundToInt(angle / (360f / count)) % count;
        }

        public void Draw()
        {
            float cx = PixelUi.ScreenWidth * 0.5f, cy = PixelUi.ScreenHeight * 0.5f;
            int count = EntryCount();
            int selected = Selection();
            int current = CurrentEntry();
            WheelLayout layout = GameData.Layout.Wheel;

            for (int i = 0; i < count; i++)
            {
                float angle = i * Mathf.PI * 2f / count;
                Vector2 size = Rules.WheelTileSize;
                float ring = Rules.WheelTileRadius;
                var tile = new Rect(cx + Mathf.Sin(angle) * ring - size.x * 0.5f, cy - Mathf.Cos(angle) * ring - size.y * 0.5f, size.x, size.y);
                bool hot = i == selected;
                PixelUi.Box(tile, hot ? PixelUi.Accent : PixelUi.PanelLight, hot ? PixelUi.Text : i == current ? PixelUi.Info : PixelUi.EdgeDefault);
                PixelUi.Label(tile, _inventory.Get(_slots[i]).DisplayName, layout.TileFontSize, hot ? PixelUi.Ink : PixelUi.Text, TextAnchor.MiddleCenter);
            }

            // 가운데 표시와 가상 커서
            float dot = layout.CenterDot, cursorSize = layout.CursorSize;
            PixelUi.Fill(new Rect(cx - dot * 0.5f, cy - dot * 0.5f, dot, dot), PixelUi.Dim);
            var cursor = new Rect(cx + _cursor.x - cursorSize * 0.5f, cy - _cursor.y - cursorSize * 0.5f, cursorSize, cursorSize);
            PixelUi.Fill(PixelUi.Inflate(cursor, layout.CursorOutline), PixelUi.Ink);
            PixelUi.Fill(cursor, PixelUi.Accent);
        }
    }
}
