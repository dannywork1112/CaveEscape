using UnityEngine;

namespace CaveEscape
{
    /// <summary>곡괭이 연쇄 채굴 버프를 알아보게 하는 연출 수치.</summary>
    public sealed class ChainBuffLook : ScriptableObject
    {
        [Tooltip("버프 색 (곡괭이, 게이지, 화면 효과)")]
        public Color Color;
        [Tooltip("남은 시간이 이보다 짧으면 깜빡인다 (초)")]
        public float WarnTime;
        [Tooltip("깜빡이는 빠르기")]
        public float BlinkSpeed;
        [Tooltip("곡괭이가 빛나는 맥동 빠르기")]
        public float PulseSpeed;
        [Tooltip("곡괭이 날의 발광 세기")]
        public float Emission;
        [Tooltip("곡괭이 빛의 범위 (m)")]
        public float LightRange;
        [Tooltip("곡괭이 빛의 세기")]
        public float LightIntensity;
        [Tooltip("곡괭이 머리를 도는 빛 조각 수")]
        public int ShardCount;
        [Tooltip("빛 조각이 도는 반지름")]
        public float ShardRadius;
        [Tooltip("빛 조각 크기")]
        public float ShardSize;
        [Tooltip("빛 조각이 도는 빠르기 (라디안/초)")]
        public float ShardSpeed;
        [Tooltip("남은 시간 게이지의 너비 (px)")]
        public float BarWidth;
        [Tooltip("남은 시간 게이지의 높이 (px)")]
        public float BarHeight;
        [Tooltip("화면 중앙에서 게이지까지의 거리 (px)")]
        public float BarOffsetY;
        [Tooltip("남은 시간 글자 크기")]
        public int BarFontSize;
        [Tooltip("켤 때 화면 번쩍임의 진하기")]
        public float StartFlash;
        [Tooltip("끝날 때 화면 번쩍임의 진하기")]
        public float EndFlash;
        [Tooltip("켤 때 화면 흔들림")]
        public float StartShake;
    }
}
