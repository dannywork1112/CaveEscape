using UnityEngine;

namespace CaveEscape
{
    /// <summary>씬에 미리 배치한 파이프 설치대. CaveDevices가 실행할 때 이 표시를 찾아 켜고 끄는 부품과 조명을 이어 받는다.</summary>
    public class CavePadMarker : MonoBehaviour
    {
        public int Room;
        public Renderer[] Tinted;
        public Light Glow;
    }
}
