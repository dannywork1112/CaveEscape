using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>바닥 수정 무리. Vector2는 (최소값, 더해지는 무작위 폭).</summary>
    [Serializable]
    public struct CrystalCluster
    {
        [Tooltip("무리 수: 기본 + 방 반지름 x 비례")]
        public float Base;
        public float PerRadius;
        [Tooltip("방 가운데에서의 거리 비율")]
        public Vector2 Distance;
        [Tooltip("무리당 수정 수: 최소 + 무작위(Extra 미만)")]
        public int Min;
        public int Extra;
        public Vector2 MainHeight;
        public Vector2 SideHeight;
        public Vector2 Width;
        [Tooltip("무리 안에서 흩어지는 폭")]
        public float Spread;
        [Tooltip("기울기 (도)")]
        public float Tilt;
    }
}
