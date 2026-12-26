using UnityEngine;

namespace CaveEscape
{
    /// <summary>효과음의 합성 값과 재생 설정.</summary>
    public sealed class SoundRules : ScriptableObject
    {
        [Tooltip("전체 음량")]
        public float MasterVolume;
        [Tooltip("동시에 낼 수 있는 소리 수")]
        public int PoolSize;
        [Tooltip("이 거리 안은 최대 음량")]
        public float MinDistance;
        [Tooltip("들리는 최대 거리")]
        public float MaxDistance;
        [Tooltip("합성 씨앗 (같으면 같은 소리)")]
        public int Seed;
        [Tooltip("튕기는 소리")]
        public ImpactSound Clang;
        [Tooltip("강타")]
        public ImpactSound Boom;
        [Tooltip("게이지 시작")]
        public SweepSound Riser;
        [Tooltip("강타 명중")]
        public ImpactSound Burst;
        [Tooltip("동굴 울림")]
        public ImpactSound Rumble;
        [Tooltip("기술 발동")]
        public ToneSound Power;
        [Tooltip("가벼운 휘두름")]
        public WhooshSound SwingLight;
        [Tooltip("무거운 휘두름")]
        public WhooshSound SwingHeavy;
        [Tooltip("흡입")]
        public ToneSound Pop;
        [Tooltip("판매")]
        public ToneSound Coin;
        [Tooltip("알림")]
        public ToneSound Chime;
        [Tooltip("구매")]
        public ToneSound Buy;
        [Tooltip("거절")]
        public ToneSound Deny;
        [Tooltip("탱크 가득")]
        public ToneSound Full;
        [Tooltip("청소기 흡입")]
        public LoopSound VacuumLoop;
        [Tooltip("내뿜기")]
        public LoopSound BlowLoop;
        [Tooltip("판매음 최소 간격")]
        public float CoinInterval;
        [Tooltip("판매음 음량")]
        public float CoinVolume;
        [Tooltip("판매음 음높이 범위")]
        public Vector2 CoinPitch;
        [Tooltip("알림 음량")]
        public float ChimeVolume;
        [Tooltip("구매 음량")]
        public float BuyVolume;
        [Tooltip("거절 음량")]
        public float DenyVolume;
    }
}
