using UnityEngine;

namespace CaveEscape
{
    /// <summary>파이프 설치대 하나의 상태와 표시 부품.</summary>
    public sealed class PipePad
    {
        readonly Renderer[] _tinted; // 켜고 끌 때 재질을 바꾸는 부품
        readonly Light _glow;

        public int Room { get; }
        public Vector3 Center { get; }
        public bool On { get; private set; }

        public PipePad(int room, Vector3 center, Renderer[] tinted, Light glow)
        {
            Room = room;
            Center = center;
            _tinted = tinted;
            _glow = glow;
        }

        public void SetOn(bool on, PipeMaterials materials)
        {
            On = on;
            foreach (Renderer r in _tinted) r.sharedMaterial = on ? materials.On : materials.Off;
            _glow.enabled = on;
        }
    }
}
