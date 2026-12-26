namespace CaveEscape
{
    /// <summary>청소기의 주 동작: 조각 흡입.</summary>
    public sealed class SuctionAction : ToolAction
    {
        readonly VacuumController _vacuum;

        public SuctionAction(VacuumController vacuum) => _vacuum = vacuum;

        public override void Tick(in ToolInput input) => _vacuum.Suck = input.Enabled && input.PrimaryHeld;
    }
}
