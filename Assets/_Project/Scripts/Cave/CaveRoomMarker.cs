using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 동굴 방 하나의 위치와 크기를 씬에서 정한다. 오브젝트를 옮기면 위치, Scene 뷰의 반지름 핸들이나 인스펙터로 크기를 바꾼다.
    /// 메뉴 Tools > Cave Escape > 동굴 맵 > 방 배치 저장으로 Resources/CaveRooms.json에 저장해야 게임에 반영된다.
    /// </summary>
    public class CaveRoomMarker : MonoBehaviour
    {
        [Tooltip("0 시작, 1~10 단서, 11 출구. 번호는 바꾸지 마세요.")]
        public int Index;

        [Tooltip("방 반지름 (m)")]
        public float Radius = 3f;

        [Tooltip("방 가운데의 천장 높이 (m)")]
        public float Height = 4f;

        [Tooltip("0번(시작) 마커에서만 쓴다. 흙, 바위, 화강암, 광맥 경계 원을 항상 보여 준다.")]
        public bool ShowTierRings = true;
    }
}
