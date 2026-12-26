namespace CaveEscape
{
    /// <summary>플레이어가 가진 도구와 지금 든 도구. 조작은 든 도구에만 전달한다.</summary>
    public sealed class PlayerTools
    {
        readonly HandTool _weapon;
        readonly HandTool _vacuum;
        HandTool _last;

        public PlayerTools(WeaponInventory inventory, StrikeRunner runner, VacuumController vacuum)
        {
            Inventory = inventory;

            // 모든 무기가 같은 도구를 쓴다. 무기별 차이는 인벤토리의 현재 무기 데이터와 해금된 기술이 정한다.
            _weapon = new HandTool(new StrikeAction(runner), new WeaponSkillAction(runner));

            _vacuum = new HandTool(new SuctionAction(vacuum), new BlowAction(vacuum));
        }

        public WeaponInventory Inventory { get; }

        public HandTool Current => Inventory.VacuumEquipped ? _vacuum : _weapon;

        public void Use(in ToolInput input)
        {
            HandTool tool = Current;
            if (tool != _last)
            {
                _last?.Cancel();
                _last = tool;
            }

            tool.Use(input);
        }
    }
}
