using UnityEngine;

namespace CaveEscape
{
    /// <summary>특수 기술의 소리(음량, 음높이)와 고리·번쩍임.</summary>
    public sealed class SkillFxRules : ScriptableObject
    {
        [Tooltip("연쇄 채굴 시작")]
        public SoundMix ChainStartSound;
        [Tooltip("연쇄 채굴 종료")]
        public SoundMix ChainEndSound;
        [Tooltip("초강타 폭발")]
        public SoundMix BurstSound;
        [Tooltip("초강타 저음")]
        public SoundMix BoomSound;
        [Tooltip("초강타 울림")]
        public SoundMix BurstRumbleSound;
        [Tooltip("연속 공격 기본")]
        public SoundMix ComboSound;
        [Tooltip("단계당 증가")]
        public SoundMix ComboSoundStep;
        [Tooltip("분노 시작")]
        public SoundMix RagePowerSound;
        [Tooltip("분노 시작 울림")]
        public SoundMix RageRumbleSound;
        [Tooltip("분노 취소")]
        public SoundMix RageCancelSound;
        [Tooltip("분노 종료")]
        public SoundMix RageEndSound;
        [Tooltip("충전 1단계")]
        public SoundMix ChargeStrongSound;
        [Tooltip("충전 2단계 울림")]
        public SoundMix ChargeRumbleSound;
        [Tooltip("충전 2단계 상승음")]
        public SoundMix ChargeRiserSound;
        [Tooltip("충전 강타 발동")]
        public SoundMix ChargeReleaseSound;
        [Tooltip("고리가 생기는 거리")]
        public float RingDistance;
        [Tooltip("초강타 고리 색")]
        public Color BurstRingColor;
        [Tooltip("초강타 고리 거리")]
        public float BurstRingDistance;
        [Tooltip("연속 공격 번쩍임 색")]
        public Color ComboFlashColor;
        [Tooltip("번쩍임 (기본, 단계당)")]
        public Vector2 ComboFlash;
        [Tooltip("단계당 흔들림")]
        public float ComboTrauma;
        [Tooltip("흔들림 상한")]
        public float ComboTraumaCap;
        [Tooltip("분노 고리 색")]
        public Color RageRingColor;
        [Tooltip("흔들리기 시작하는 충전 비율")]
        public float ChargeShakeFrom;
        [Tooltip("충전 흔들림 (기본, 추가)")]
        public Vector2 ChargeShake;
    }
}
