using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>문구 하나: 키와 화면에 보이는 문장.</summary>
    [Serializable]
    public struct TextEntry
    {
        public string Key;
        [TextArea]
        public string Text;
    }
}
