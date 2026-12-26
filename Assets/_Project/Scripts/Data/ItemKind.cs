namespace CaveEscape
{
    /// <summary>무기 강화의 효과 종류. 에셋에 숫자로 저장되므로 새 항목은 끝에 붙인다.</summary>
    public enum ItemKind
    {
        None = -1,
        Speed, Blocks, Layers, RageNeed, RageTime, Range, ChargeMove, ChargeTime,
        ChainUnlock, ChainMax, ChainCooldown, RageUnlock, StrongUnlock, SuperUnlock,
        ChainDuration, WaveCount, WaveTime,
    }
}
