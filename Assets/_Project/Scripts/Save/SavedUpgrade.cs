using System;

namespace CaveEscape
{
    /// <summary>강화 항목 하나의 단계. 순번이 아니라 이름으로 찾아 항목이 늘어도 어긋나지 않게 한다.</summary>
    [Serializable]
    public struct SavedUpgrade
    {
        public string Owner; // 무기 에셋 이름. 청소기는 비운다
        public string Item;
        public int Level;
    }
}
