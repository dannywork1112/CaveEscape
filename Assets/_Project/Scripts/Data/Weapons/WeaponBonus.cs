namespace CaveEscape
{
    /// <summary>무기 업그레이드가 어떤 레벨까지 더해 준 값.</summary>
    public struct WeaponBonus
    {
        public int Blocks, Layers;       // 한 번에 깨는 칸 수와 층 수에 더한다
        public float SpeedBoost;         // 공격 속도 증가 비율 (0.1 = +10%)
        public float Range;              // 사거리에 더한다 (m)
        public int ComboLess;            // 분노에 필요한 연속 공격 횟수에서 뺀다
        public float RageTime;           // 분노 지속시간에 더한다 (초)
        public float ChargeMove;         // 해머 충전 중 이동 속도 배율
        public float ChargeLess;         // 해머 최대 충전 시간에서 뺀다 (초)
        public bool Chain;               // 곡괭이 연쇄 채굴 해금
        public bool Rage, Strong, Super; // 주먹 난타, 해머 강타, 해머 초강타 해금
        public int ChainMax;             // 연쇄 채굴 중 곡괭이질 한 번에 더 깨는 최대 칸 수
        public float ChainDuration;      // 연쇄 채굴 지속시간 (초)
        public float ChainCooldown;      // 연쇄 채굴 재사용 시간 (초)
        public int WaveCount;            // 검기 수에 더한다
        public float WaveTime;           // 검기 지속시간에 더한다 (초)
    }
}
