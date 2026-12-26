namespace CaveEscape
{
    /// <summary>강화 구매 처리. 무기와 청소기에 똑같이 적용하는 규칙(단서 상한, 비용)만 가진다.</summary>
    public sealed class UpgradeShop
    {
        int _clueCount = int.MaxValue;  // 지금까지 얻은 단서 수. 동굴이 아니면 모두 열려 있다

        public int Cap(IUpgradable target, int item) => target.Cap(item, _clueCount);

        /// <summary>한 단계 산다. 상한이거나 돈이 모자라면 false.</summary>
        public bool TryBuy(IUpgradable target, int item, Wallet wallet)
        {
            int level = target.Level(item);
            if (level >= Cap(target, item)) return false;
            // 디버그 모드에서는 돈을 확인하지도, 빼지도 않는다
            if (!PerfOverlay.DebugMode && !wallet.TrySpend(target.Stat(item).Cost(level))) return false;
            target.Raise(item);
            return true;
        }

        /// <summary>얻은 단서 수를 알려 준다. 살 수 있는 상한이 따라 바뀐다.</summary>
        public void SetClueCount(int clues) => _clueCount = clues;

        /// <summary>단서 상한을 모두 푼다 (디버그용).</summary>
        public void OpenAll() => _clueCount = int.MaxValue;
    }
}
