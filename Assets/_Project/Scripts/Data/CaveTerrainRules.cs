using UnityEngine;

namespace CaveEscape
{
    /// <summary>동굴 지형의 크기, 방 배치, 벽 종류.</summary>
    public sealed class CaveTerrainRules : ScriptableObject
    {
        [Tooltip("설계 칸 한 변 (m)")]
        public float DesignCell;
        [Tooltip("실제 격자 칸 한 변 (m). 작을수록 블록이 잘다")]
        public float Cell;
        [Tooltip("가로, 높이, 세로 (설계 칸)")]
        public Vector3Int DesignDim;
        [Tooltip("채우기 방식이나 아래 모양 값을 바꾸면 올린다 (미리 만든 지형을 다시 만들게 한다)")]
        public int FillVersion;
        [Tooltip("기본 방 배치. 0 시작, 가운데는 단서, 마지막은 출구")]
        public CaveLayout.RoomData[] DefaultRooms;
        [Tooltip("방 가장자리의 울퉁불퉁한 정도 (반지름 비율)")]
        public float RoomEdgeNoise;
        [Tooltip("방 가장자리 노이즈 주파수")]
        public float RoomEdgeFrequency;
        [Tooltip("방마다 노이즈를 다르게 하는 값")]
        public float RoomNoiseSeed;
        [Tooltip("방 가장자리에서 천장이 낮아지는 칸 수")]
        public float DomeDrop;
        [Tooltip("방의 최소 높이 (칸)")]
        public int MinRoomHeight;
        [Tooltip("항상 남기는 천장 두께 (설계 칸)")]
        public float CeilingReserve;
        [Tooltip("시작방 가운데에서 시작 위치까지 (설계 칸)")]
        public float SpawnOffsetZ;
        [Tooltip("시작방 가운데에서 분쇄기까지 (설계 칸)")]
        public float CrusherOffsetZ;
        [Tooltip("벽 종류 경계 노이즈 주파수")]
        public float TierNoiseFrequency;
        [Tooltip("벽 종류 경계 노이즈 위치")]
        public float TierNoiseSeed;
        [Tooltip("벽 종류 경계가 흔들리는 거리 (설계 칸)")]
        public float TierNoiseAmplitude;
        [Tooltip("벽 종류. 가까운 것부터")]
        public WallTier[] Tiers;
    }
}
