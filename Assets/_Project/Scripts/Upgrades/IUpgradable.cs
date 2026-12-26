namespace CaveEscape
{
    /// <summary>강화할 수 있는 것. 자기 항목과 단계, 단서별 상한을 스스로 가진다.</summary>
    public interface IUpgradable
    {
        int Count { get; }
        UpgradeStat Stat(int item);
        int Level(int item);
        /// <summary>단서를 clues개 얻었을 때 살 수 있는 최대 단계. 0이면 아직 해금되지 않았다.</summary>
        int Cap(int item, int clues);
        void Raise(int item);
        void ResetLevels();
        void MaxLevels();
    }
}
