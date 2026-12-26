using UnityEngine;

namespace CaveEscape
{
    /// <summary>동굴 탈출의 설정값. 판정 거리와 안내 표시 시간.</summary>
    [CreateAssetMenu(menuName = "CaveEscape/Cave Config", fileName = "CaveConfig")]
    public sealed class CaveConfig : ScriptableObject
    {
        [Header("판정 거리")]
        [Tooltip("단서를 조사할 수 있는 거리 (m)")]
        public float ClueReach;
        [Tooltip("출구에 닿았다고 보는 거리 (m)")]
        public float ExitReach;
        [Tooltip("위아래 차이가 이보다 크면 닿지 않은 것으로 본다 (m)")]
        public float HeightTolerance;

        [Header("안내 표시 시간 (초)")]
        [Tooltip("시작 안내 시간")]
        public float IntroSeconds;
        [Tooltip("단서 안내 시간")]
        public float ClueSeconds;
        [Tooltip("다시 시작 안내 시간")]
        public float RestartSeconds;
    }
}
