using UnityEngine;

namespace CaveEscape
{
    /// <summary>마우스 커서 잠금.</summary>
    public static class DigCursor
    {
        public static bool Locked => Cursor.lockState == CursorLockMode.Locked;

        public static void Lock(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
