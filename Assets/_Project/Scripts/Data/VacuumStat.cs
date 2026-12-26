using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>청소기 능력치. 공통 능력치 정의에 단서별 상한을 더했다.</summary>
    [Serializable]
    public sealed class VacuumStat : UpgradeStat
    {
        [Tooltip("단서 수가 적은 것부터")]
        public ClueCap[] Caps = new ClueCap[0];

        /// <summary>단서를 clues개 얻었을 때의 최대 레벨. 상한을 정하지 않았으면 MaxLevel.</summary>
        public int CapAt(int clues)
        {
            int level = MaxLevel;
            foreach (ClueCap cap in Caps)
                if (cap.Clue <= clues) level = cap.MaxLevel;
            return Mathf.Min(MaxLevel, level);
        }
    }
}
