using UnityEngine;

namespace CaveEscape
{
    /// <summary>지형 블록의 파괴, 조각, 색.</summary>
    public sealed class TerrainRules : ScriptableObject
    {
        [Tooltip("금이 갈수록 어두워지는 정도")]
        public float CrackDarken;
        [Tooltip("한 스텝에 조각으로 바꾸는 무너진 블록 수")]
        public int FallPerStep;
        [Tooltip("조각이 튀어나오는 기준점을 타격점에서 뒤로 물리는 거리 (m)")]
        public float ThrowSourceOffset;
        [Tooltip("타격 주변의 굳은 조각을 깨우는 여유 거리 (m)")]
        public float WakeMargin;
        [Tooltip("연쇄 채굴 때 조각을 깨우는 반지름 (m)")]
        public float ChainWakeRadius;
        [Tooltip("블록 칸에 대한 조각 크기 비율. 1보다 작아야 처음부터 겹치지 않는다")]
        public float DebrisScale;
        [Tooltip("조각이 좌우로 흩어지는 무작위 정도")]
        public float LeanJitter;
        [Tooltip("위로 튀는 힘의 무작위 배율 (최소, 최대)")]
        public Vector2 LiftRange;
        [Tooltip("조각 밝기의 무작위 배율")]
        public Vector2 DebrisShadeRange;
        [Tooltip("조각에 섞는 색")]
        public Color DebrisTint;
        [Tooltip("조각에 색을 섞는 비율")]
        public float DebrisTintMix;
        [Tooltip("블록 밝기의 무작위 배율")]
        public Vector2 BlockShadeRange;
        [Tooltip("이 높이 (m)부터 천장으로 본다")]
        public float CeilingHeight;
        [Tooltip("천장 밝기 배율")]
        public float CeilingShade;
        [Tooltip("블록 한 변의 허용 범위 (m)")]
        public Vector2 CellSizeRange;
        [Tooltip("떨어진 조각의 물리")]
        public PhysicsTuning DebrisPhysics;
    }
}
