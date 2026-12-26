using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>뾰족한 장식 한 종류. Vector2는 (최소값, 더해지는 무작위 폭).</summary>
    [Serializable]
    public struct SpikeGroup
    {
        [Tooltip("개수: 기본 + 방 반지름 x 비례")]
        public int Base;
        public float PerRadius;
        [Tooltip("방 가운데에서의 거리 비율")]
        public Vector2 Distance;
        [Tooltip("높이 (천장 장식은 길이)")]
        public Vector2 Height;
        public Vector2 Width;
        [Tooltip("기울기 (도). 천장 수정만 쓴다")]
        public float Tilt;

        public int CountFor(float radius) => Base + (int)(radius * PerRadius);
    }
}
