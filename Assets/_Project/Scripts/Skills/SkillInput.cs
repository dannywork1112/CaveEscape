namespace CaveEscape
{
    /// <summary>한 프레임의 특수 공격 입력.</summary>
    public readonly struct SkillInput
    {
        public readonly bool Enabled;        // 게임 입력을 받는 상태
        public readonly bool PrimaryPressed, PrimaryHeld, SecondaryPressed;
        public readonly bool HitPending;     // 보낸 타격이 아직 처리되지 않았다
        public readonly bool AttackReady;    // 타격 간격이 지나 새 공격을 시작할 수 있다

        public SkillInput(bool enabled, bool primaryPressed, bool primaryHeld, bool secondaryPressed, bool hitPending, bool attackReady)
        {
            Enabled = enabled;
            PrimaryPressed = primaryPressed;
            PrimaryHeld = primaryHeld;
            SecondaryPressed = secondaryPressed;
            HitPending = hitPending;
            AttackReady = attackReady;
        }
    }
}
