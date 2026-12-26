using UnityEngine;

namespace CaveEscape
{
    /// <summary>특수 공격 게이지의 배치, 색, 문구.</summary>
    public sealed class SkillHudRules : ScriptableObject
    {
        [Tooltip("조준점에서 막대까지")]
        public float BarOffsetY;
        [Tooltip("충전 막대 크기")]
        public Vector2 ChargeBarSize;
        [Tooltip("초강타 구간의 흔들림")]
        public float ChargeShake;
        [Tooltip("흔들림 빠르기")]
        public float ChargeShakeSpeed;
        [Tooltip("단계 글자 크기")]
        public int ChargeFontSize;
        [Tooltip("분노 게이지 깜빡임")]
        public float RagePulseSpeed;
        [Tooltip("분노 게이지가 밝아질 때 색")]
        public Color RagePulseColor;
        [Tooltip("밝아지는 정도")]
        public float RagePulseAmount;
        [Tooltip("분노 게이지 떨림")]
        public float RageJitter;
        [Tooltip("연속 공격이 이 값 이상이면 게이지 표시")]
        public float ComboShowFrom;
        [Tooltip("게이지 1/3 미만")]
        public Color ComboLow;
        [Tooltip("게이지 2/3 미만")]
        public Color ComboMid;
        [Tooltip(") 모양 게이지 크기")]
        public float ArcSize;
        [Tooltip("분노 게이지 떨림 빠르기 (가로, 세로)")]
        public Vector2 RageJitterSpeed;
        [Tooltip("충전 막대의 단계 눈금 너비")]
        public float ChargeMarkWidth;
        [Tooltip("단계 눈금이 막대 위아래로 나오는 길이")]
        public float ChargeMarkOvershoot;
        [Tooltip("충전 막대에서 단계 이름까지")]
        public float ChargeLabelOffset;
        [Tooltip("단계 이름 칸 높이")]
        public float ChargeLabelHeight;
        [Tooltip("게이지가 이 비율부터 가운데 색")]
        public float ComboMidAt;
        [Tooltip("게이지가 이 비율부터 빨강")]
        public float ComboHighAt;
        [Tooltip(") 모양 게이지 바탕 그림")]
        public Texture2D ArcTrack;
        [Tooltip("채움 그림 시트")]
        public Texture2D ArcFill;
        [Tooltip("채움 시트의 칸 수")]
        public int ArcFrames;
        [Tooltip("채움 시트의 가로 칸 수")]
        public int ArcColumns;
        [Tooltip("연쇄 남은 시간 글자 칸의 여유 높이")]
        public float ChainLabelPadding;
        [Tooltip("글자와 막대 사이")]
        public float ChainLabelGap;
    }
}
