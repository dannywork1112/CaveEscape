namespace CaveEscape
{
    /// <summary>분쇄기 판매 결과를 받아 지갑에 반영한다. 판매 처리는 VoxelSellSystem이 한다.</summary>
    public sealed class SellStation
    {
        readonly DigEcs _ecs;
        readonly Wallet _wallet;
        readonly MoneyPopups _popups;
        readonly GameFx _fx;

        public SellStation(DigEcs ecs, Wallet wallet, MoneyPopups popups, GameFx fx)
        {
            _ecs = ecs;
            _wallet = wallet;
            _popups = popups;
            _fx = fx;
        }

        public bool Pouring { get; private set; }

        public void Update()
        {
            if (_ecs.Sell.IsEmptyIgnoreFilter) return;

            VoxelSell sell = _ecs.Sell.GetSingleton<VoxelSell>();
            sell.PieceValue = GameData.SellRules.PieceValue;
            _popups.Add(sell.Money - _wallet.Money, sell.Pouring);
            if (sell.Money > _wallet.Money) _fx.Coin();
            _wallet.Sync(sell.Money);
            Pouring = sell.Pouring;
            _ecs.Sell.SetSingleton(sell);
        }
    }
}
