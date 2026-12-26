namespace CaveEscape
{
    /// <summary>무기의 보조 동작: 든 무기에서 해금된 특수 기술을 쓴다. 분노와 충전처럼 지속되는 처리는 <see cref="SkillSet"/>이 한다.</summary>
    public sealed class WeaponSkillAction : ToolAction
    {
        readonly StrikeRunner _runner;

        public WeaponSkillAction(StrikeRunner runner) => _runner = runner;

        public override void Press() => _runner.UseSpecial(0);
    }
}
