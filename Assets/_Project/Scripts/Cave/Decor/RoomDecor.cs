using UnityEngine;

namespace CaveEscape
{
    /// <summary>방 하나의 장식 묶음. 멀어지면 통째로 끈다.</summary>
    public sealed class RoomDecor
    {
        public GameObject Root { get; }
        public Vector3 Center { get; }
        public Light Light { get; }

        public RoomDecor(GameObject root, Vector3 center, Light light)
        {
            Root = root;
            Center = center;
            Light = light;
        }
    }
}
