namespace CaveEscape
{
    /// <summary>불러온 단서 수에 맞춰 강화 상한을 다시 건다. 저장하는 값은 동굴이 가진다.</summary>
    public sealed class ClueLimit : ISaveable
    {
        readonly UpgradeShop _shop;
        readonly CaveManager _cave;

        public ClueLimit(UpgradeShop shop, CaveManager cave)
        {
            _shop = shop;
            _cave = cave;
        }

        public void Capture(SaveData data) { }

        public void Restore(SaveData data) => _shop.SetClueCount(_cave.FoundClues);
    }
}
