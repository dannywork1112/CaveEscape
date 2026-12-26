namespace CaveEscape
{
    /// <summary>무기의 주 동작: 좌클릭을 누르는 동안 타격을 요청한다.</summary>
    public sealed class StrikeAction : ToolAction
    {
        readonly StrikeRunner _runner;

        public StrikeAction(StrikeRunner runner) => _runner = runner;

        public override void Tick(in ToolInput input) => _runner.PrimaryHeld = input.PrimaryHeld;
    }
}
