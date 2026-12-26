namespace CaveEscape
{
    /// <summary>손에 드는 도구의 원형: 주 동작(좌클릭) + 보조 동작(우클릭).</summary>
    public sealed class HandTool
    {
        readonly ToolAction _primary;
        readonly ToolAction _secondary;

        public HandTool(ToolAction primary, ToolAction secondary)
        {
            _primary = primary;
            _secondary = secondary;
        }

        public void Use(in ToolInput input)
        {
            if (input.Enabled && input.SecondaryPressed) _secondary.Press();
            _primary.Tick(input);
            _secondary.Tick(input);
        }

        public void Cancel()
        {
            _primary.Cancel();
            _secondary.Cancel();
        }
    }
}
