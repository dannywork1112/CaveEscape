using System;

namespace CaveEscape
{
    /// <summary>강화 단계 기록. 항목이 무엇인지는 모르고 번호별 단계만 센다. 무기와 청소기가 하나씩 가진다.</summary>
    public sealed class UpgradeLevels
    {
        readonly int[] _levels;

        public UpgradeLevels(int count) => _levels = new int[count];

        public int this[int item] => _levels[item];
        public void Raise(int item) => _levels[item]++;
        public void Set(int item, int level) => _levels[item] = level;
        public void Clear() => Array.Clear(_levels, 0, _levels.Length);
    }
}
