using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>강화 옵션과 화면에 보이는 이름.</summary>
    [Serializable]
    public struct EffectName
    {
        public UpgradeTarget Target;
        [Tooltip("문구 키 (StringTable)")]
        public string LabelKey;
        public string Label => StringTable.Get(LabelKey);
    }
}
