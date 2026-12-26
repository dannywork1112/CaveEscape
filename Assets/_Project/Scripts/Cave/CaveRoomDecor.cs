using UnityEngine;

namespace CaveEscape
{
    /// <summary>씬에 미리 배치한 방 하나의 장식 묶음. 플레이어가 멀면 CaveDecor가 이 오브젝트를 꺼 둔다.</summary>
    public class CaveRoomDecor : MonoBehaviour
    {
        public int Room;
        public Vector3 Center;
    }
}
