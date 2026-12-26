namespace CaveEscape
{
    /// <summary>저장할 상태를 가진 것. 자기 값을 스스로 내보내고 되돌린다.</summary>
    public interface ISaveable
    {
        void Capture(SaveData data);
        void Restore(SaveData data);
    }
}
