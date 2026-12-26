using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>타격 뒤 붕괴 설정.</summary>
    [Serializable]
    public class StrikeCollapseSettings
    {
        [Tooltip("타격 뒤 받침을 잃은 덩어리를 무너뜨릴지")]
        public bool Enabled = true;
    }
}
