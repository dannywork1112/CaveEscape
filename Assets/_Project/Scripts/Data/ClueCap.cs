using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>단서를 이만큼 얻으면 이 레벨까지 살 수 있다.</summary>
    [Serializable]
    public struct ClueCap
    {
        [Tooltip("필요한 단서 수")]
        public int Clue;
        [Tooltip("살 수 있는 최대 레벨")]
        public int MaxLevel;
    }
}
