namespace CaveEscape
{
    /// <summary>번 돈. 원본 값은 ECS의 <see cref="VoxelSell"/>에 있고 여기서는 읽기와 지출만 한다.</summary>
    public sealed class Wallet : ISaveable
    {
        readonly DigEcs _ecs;

        public Wallet(DigEcs ecs) => _ecs = ecs;

        public long Money { get; private set; }

        /// <summary>판매 시스템이 갱신한 금액을 받아 온다.</summary>
        public void Sync(long money) => Money = money;

        /// <summary>돈을 낸다. 모자라면 아무것도 하지 않고 false.</summary>
        public bool TrySpend(long cost)
        {
            if (_ecs.Sell.IsEmptyIgnoreFilter) return false;
            VoxelSell sell = _ecs.Sell.GetSingleton<VoxelSell>();
            if (sell.Money < cost) return false;
            sell.Money -= cost;
            _ecs.Sell.SetSingleton(sell);
            Money = sell.Money;
            return true;
        }

        public void Capture(SaveData data) => data.Money = Money;

        public void Restore(SaveData data)
        {
            if (_ecs.Sell.IsEmptyIgnoreFilter) return;
            VoxelSell sell = _ecs.Sell.GetSingleton<VoxelSell>();
            sell.Money = data.Money;
            _ecs.Sell.SetSingleton(sell);
            Money = data.Money;
        }

        public void Clear()
        {
            if (!_ecs.Sell.IsEmptyIgnoreFilter)
            {
                VoxelSell sell = _ecs.Sell.GetSingleton<VoxelSell>();
                sell.Money = 0;
                _ecs.Sell.SetSingleton(sell);
            }

            Money = 0;
        }
    }
}
