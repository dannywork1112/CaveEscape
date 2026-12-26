using UnityEngine;

namespace CaveEscape
{
    /// <summary>화면에 잠깐 띄우는 알림 한 줄.</summary>
    public sealed class Notice
    {
        float _until;

        public string Text { get; private set; }
        public bool Visible => Time.unscaledTime < _until;

        public void Show(string text, float seconds)
        {
            Text = text;
            _until = Time.unscaledTime + seconds;
        }
    }
}
