using System;
using System.Collections.Generic;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 눌러서 목록을 펼치는 선택 칸. 한 번에 하나만 펼친다.
    /// 칸들을 모두 그린 뒤 <see cref="DrawList"/>를 불러야 목록이 맨 위에 그려진다.
    /// </summary>
    public sealed class Dropdown
    {
        const float ScreenMargin = 8f;

        readonly List<string> _options = new();
        string _openId;
        Rect _field;
        int _selected;
        Action<int> _choose;

        public bool IsOpen => _openId != null;

        public void Close() => _openId = null;

        /// <summary>선택 칸을 그린다. 펼쳐져 있는 동안에는 fill로 항목을 채운다. fill은 고른 순번을 돌려준다.</summary>
        public void Field(Rect r, string id, string text, bool enabled, int fontSize, Func<List<string>, int> fill, Action<int> choose)
        {
            // 펼친 목록 뒤의 칸은 눌리지 않아야 한다
            if (PixelUi.Button(r, text + "  ▼", enabled, PixelUi.Accent, fontSize, !IsOpen))
            {
                _openId = id;
                return;
            }
            if (_openId != id) return;

            _field = r;
            _options.Clear();
            _selected = fill(_options);
            _choose = choose;
        }

        /// <summary>펼친 목록. 화면 아래로 넘치면 위로 올리고, 화면보다 길면 여러 줄로 나눈다.</summary>
        public void DrawList(float itemHeight, int fontSize)
        {
            if (!IsOpen || _options.Count == 0) return;

            int maxRows = Mathf.Max(1, Mathf.FloorToInt((PixelUi.ScreenHeight - ScreenMargin * 2f) / itemHeight));
            int columns = Mathf.CeilToInt(_options.Count / (float)maxRows);
            int rows = Mathf.CeilToInt(_options.Count / (float)columns);
            float width = _field.width / columns;
            float y = Mathf.Max(ScreenMargin, Mathf.Min(_field.yMax, PixelUi.ScreenHeight - rows * itemHeight - ScreenMargin));

            var area = new Rect(_field.x, y, _field.width, rows * itemHeight);
            PixelUi.Panel(area, PixelUi.Accent);

            for (int i = 0; i < _options.Count; i++)
            {
                var item = new Rect(area.x + i / rows * width, area.y + i % rows * itemHeight, width, itemHeight);
                Color accent = i == _selected ? PixelUi.Good : PixelUi.Accent;
                if (!PixelUi.Button(item, _options[i], true, accent, fontSize)) continue;

                _choose(i);
                Close();
                return;
            }

            // 목록 바깥을 누르면 닫는다 (단추가 받은 클릭은 여기까지 오지 않는다)
            if (Event.current.type == EventType.MouseDown) Close();
        }
    }
}
