namespace CaveEscape
{
    /// <summary>청소기의 보조 동작: 모은 조각 내뿜기.</summary>
    public sealed class BlowAction : ToolAction
    {
        readonly VacuumController _vacuum;

        public BlowAction(VacuumController vacuum) => _vacuum = vacuum;

        public override void Tick(in ToolInput input) => _vacuum.Blow = input.Enabled && input.SecondaryHeld;
    }
}
