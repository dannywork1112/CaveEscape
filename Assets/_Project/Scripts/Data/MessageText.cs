using UnityEngine;

namespace CaveEscape
{
    /// <summary>플레이 중 안내의 표시 시간. 문구는 StringTable에 있다.</summary>
    public sealed class MessageText : ScriptableObject
    {
        [Tooltip("짧은 안내를 보여 주는 시간 (초)")]
        public float ShortTime;
        [Tooltip("전체 해금 안내 시간 (초)")]
        public float DebugTime;
        [Tooltip("획득 안내 시간 (초)")]
        public float AcquiredTime;
        [Tooltip("화면 중앙에서 판매 안내까지 위로 올린 거리")]
        public float SellingOffsetY;
    }
}
