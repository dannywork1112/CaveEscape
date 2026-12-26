using UnityEngine;

namespace CaveEscape
{
    /// <summary>분쇄기의 입구 크기, 위치, 빨려 들어가는 연출.</summary>
    public sealed class SellRules : ScriptableObject
    {
        [Tooltip("입구의 반폭 x (m)")]
        public float InletHalfX;
        [Tooltip("입구의 반폭 z (m)")]
        public float InletHalfZ;
        [Tooltip("입구가 조각을 받는 높이 (m)")]
        public float InletTop;
        [Tooltip("갈려 들어가는 시간 (초)")]
        public float FlightTime;
        [Tooltip("시간의 무작위 배율")]
        public Vector2 FlightTimeRange;
        [Tooltip("분쇄 중 표시가 남는 시간 (초)")]
        public float PouringHold;
        [Tooltip("도착점의 흩어짐 (m)")]
        public float LandingSpread;
        [Tooltip("입구 아래로 내려가는 깊이 (m)")]
        public float LandingDepth;
        [Tooltip("도착할 때 남는 크기 비율")]
        public float EndScaleRatio;
        [Tooltip("날아가며 솟는 높이 (m)")]
        public float ArcHeight;
        [Tooltip("날아가며 도는 빠르기")]
        public float SpinSpeed;
        [Tooltip("크기가 줄어드는 빠르기 배율")]
        public float ShrinkSpeed;
        [Tooltip("분쇄기에 넣은 조각 하나의 값 (원)")]
        [Range(1, 100)] public int PieceValue;
    }
}
