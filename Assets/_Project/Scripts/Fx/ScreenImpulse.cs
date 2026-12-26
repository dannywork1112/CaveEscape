using UnityEngine;

namespace CaveEscape
{
    /// <summary>한 번의 연출이 화면에 주는 충격 값. 0인 항목은 적용하지 않는다.</summary>
    [System.Serializable]
    public struct ScreenImpulse
    {
        public float Trauma, TraumaCap;  // 흔들림 증가량과 상한
        public float Kick;               // 타격 반동
        public Color Flash;              // 번쩍임 색
        public float FlashAlpha;
        public float Fov, Lens, Chroma;  // 시야각, 왜곡, 색 번짐
        public float Rumble;             // 이어지는 울림 시간(초)
    }
}
