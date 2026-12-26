using UnityEngine;

namespace CaveEscape
{
    /// <summary>창 안의 상대 위치를 화면 위치로 바꾼다.</summary>
    public static class LayoutMath
    {
        /// <summary>local.x가 음수면 오른쪽 끝에서 잰다. local.width가 0 이하면 오른쪽 끝에서 그만큼 남기고 채운다.</summary>
        public static Rect Place(Rect parent, Rect local)
        {
            float x = local.x < 0f ? parent.xMax + local.x : parent.x + local.x;
            float width = local.width > 0f ? local.width : parent.xMax + local.width - x;
            return new Rect(x, parent.y + local.y, width, local.height);
        }
    }
}
