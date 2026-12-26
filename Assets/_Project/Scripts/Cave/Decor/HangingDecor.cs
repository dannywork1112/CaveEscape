using UnityEngine;

namespace CaveEscape
{
    /// <summary>천장에 매달린 장식. 붙은 칸을 파내면 함께 지운다.</summary>
    public sealed class HangingDecor
    {
        public GameObject Target { get; }
        public Vector3 Anchor { get; } // 천장에 붙은 점

        public HangingDecor(GameObject target, Vector3 anchor)
        {
            Target = target;
            Anchor = anchor;
        }
    }
}
