using UnityEngine;

namespace CaveEscape
{
    /// <summary>벽을 때렸을 때의 소리, 입자, 흔들림.</summary>
    public sealed class ImpactFxRules : ScriptableObject
    {
        [Tooltip("강타 예약이 유지되는 시간")]
        public float BigHitWindow;
        [Tooltip("연타로 보고 효과를 줄이는 간격")]
        public float ChainHitTime;
        [Tooltip("연타 때 최소 효과 비율")]
        public float ChainHitMin;
        [Tooltip("튕김 음량")]
        public float BlockedVolume;
        [Tooltip("타격음 음높이 범위")]
        public Vector2 HitPitch;
        [Tooltip("타격음 입체감")]
        public float HitSpatial;
        [Tooltip("튕김 불꽃 수")]
        public int BlockedSparks;
        [Tooltip("튕김 불꽃 속도")]
        public float BlockedSparkSpeed;
        [Tooltip("튕김 흔들림")]
        public float BlockedTrauma;
        [Tooltip("튕김 흔들림 상한")]
        public float BlockedTraumaCap;
        [Tooltip("튕김 반동")]
        public float BlockedKick;
        [Tooltip("이만큼 깨면 최대 효과")]
        public float FullWeightCount;
        [Tooltip("타격 음량 (기본, 조각 수 비례)")]
        public Vector2 HitVolume;
        [Tooltip("많이 깰수록 낮아지는 음")]
        public float HeavyPitchDrop;
        [Tooltip("묵직한 소리가 더해지는 조각 수")]
        public int BoomFrom;
        [Tooltip("묵직한 소리 음량 (기본, 비례)")]
        public Vector2 BoomVolume;
        [Tooltip("음높이 범위")]
        public Vector2 BoomPitch;
        [Tooltip("많이 깰수록 낮아지는 음")]
        public float BoomPitchDrop;
        [Tooltip("입체감")]
        public float BoomSpatial;
        [Tooltip("깬 칸당 파편 수")]
        public float ChipsPerCount;
        [Tooltip("연타 때 파편 비율")]
        public float ChipsChainRatio;
        [Tooltip("강타 파편 배수")]
        public int ChipsBigMultiplier;
        [Tooltip("파편 최소")]
        public int ChipsMin;
        [Tooltip("파편 최대")]
        public int ChipsMax;
        [Tooltip("기본 먼지 수")]
        public float DustBase;
        [Tooltip("이 칸 수마다 먼지 1")]
        public float CountPerDust;
        [Tooltip("먼지 최대")]
        public int DustMax;
        [Tooltip("강타 먼지 최대")]
        public int DustBigMax;
        [Tooltip("불꽃이 튀는 벽 등급")]
        public int SparkFromTier;
        [Tooltip("강타 추가 불꽃")]
        public int BigSparks;
        [Tooltip("불꽃 속도")]
        public float SparkSpeed;
        [Tooltip("반동 (기본, 비례)")]
        public Vector2 KickPower;
        [Tooltip("기본 흔들림")]
        public float TraumaBase;
        [Tooltip("칸당 흔들림")]
        public float TraumaPerCount;
        [Tooltip("등급당 흔들림")]
        public float TraumaPerTier;
        [Tooltip("흔들림 범위")]
        public Vector2 TraumaRange;
        [Tooltip("흔들림 상한")]
        public float TraumaCap;
        [Tooltip("돌가루가 쏟아지는 조각 수")]
        public int RubbleFrom;
        [Tooltip("칸당 돌가루 양")]
        public float RubblePerCount;
        [Tooltip("돌가루 양 범위 (초당)")]
        public Vector2 RubbleRate;
        [Tooltip("돌가루 시간 (최소, 최대)")]
        public Vector2 RubbleTime;
        [Tooltip("강타 흔들림")]
        public float BigTrauma;
        [Tooltip("강타 반동")]
        public float BigKick;
        [Tooltip("강타 돌가루 양")]
        public float BigRubbleRate;
        [Tooltip("강타 돌가루 시간")]
        public float BigRubbleTime;
        [Tooltip("강타 고리 색")]
        public Color BigRingColor;
    }
}
