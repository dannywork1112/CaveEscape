namespace CaveEscape
{
    /// <summary>한 프레임의 도구 조작 입력. Player가 만들어 든 도구에 넘긴다.</summary>
    public readonly struct ToolInput
    {
        public readonly bool Enabled;          // 게임 입력을 받는 상태
        public readonly bool PrimaryPressed, PrimaryHeld;
        public readonly bool SecondaryPressed, SecondaryHeld;

        public ToolInput(bool enabled, bool primaryPressed, bool primaryHeld, bool secondaryPressed, bool secondaryHeld)
        {
            Enabled = enabled;
            PrimaryPressed = primaryPressed;
            PrimaryHeld = primaryHeld;
            SecondaryPressed = secondaryPressed;
            SecondaryHeld = secondaryHeld;
        }
    }
}
