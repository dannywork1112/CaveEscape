using UnityEngine;

namespace CaveEscape
{
    /// <summary>왼쪽 위 상태판.</summary>
    [System.Serializable]
    public struct StatusLayout
    {
        public TextSlot MoneyLabel;
        public TextSlot MoneyValue;
        public TextSlot LoadLabel;
        public Rect LoadBar;
        public TextSlot LoadValue;
        public TextSlot WeaponLabel;
        public TextSlot WeaponValue;
    }
}
