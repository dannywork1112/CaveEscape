using System.Collections.Generic;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 화면에 보이는 모든 문구. 코드와 데이터 에셋은 키만 가지고 문장은 여기서 읽는다.
    /// </summary>
    [CreateAssetMenu(menuName = "CaveEscape/String Table", fileName = "StringTable")]
    public sealed class StringTable : ScriptableObject
    {
        public TextEntry[] Entries = new TextEntry[0];

        Dictionary<string, string> _lookup;

        /// <summary>키의 문장. 키가 비어 있으면 빈 문자열, 없는 키면 키를 그대로 보여 눈에 띄게 한다.</summary>
        public static string Get(string key)
        {
            if (string.IsNullOrEmpty(key)) return "";
            return GameData.Strings.Lookup.TryGetValue(key, out string text) ? text : key;
        }

        Dictionary<string, string> Lookup
        {
            get
            {
                if (_lookup != null) return _lookup;
                _lookup = new Dictionary<string, string>();
                foreach (TextEntry entry in Entries) _lookup[entry.Key] = entry.Text;
                return _lookup;
            }
        }

        // 인스펙터에서 문구를 고치면 다시 읽는다
        void OnEnable() => _lookup = null;
        void OnValidate() => _lookup = null;
    }
}
