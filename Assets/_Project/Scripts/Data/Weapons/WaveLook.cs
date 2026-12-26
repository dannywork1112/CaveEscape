using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>검기의 겉모습 (작은 검기와 큰 검기가 함께 쓴다).</summary>
    [Serializable]
    public struct WaveLook
    {
        [Tooltip("발광 세기. 1보다 크면 빛 번짐이 생긴다")]
        public float Intensity;
        [Tooltip("칼날 중심이 흰색에 가까운 정도 (0~1)")]
        public float CoreWhite;
        [Tooltip("폭에 대한 초승달 가운데 앞뒤 길이의 비율")]
        public float ChordRatio;
        [Tooltip("앞날이 들리는 각도 (도). 뒤에서도 초승달 윗면이 보인다")]
        public float Pitch;
        [Tooltip("앞뒤 길이에 대한 꼬리 길이의 배율")]
        public float TrailLength;
        [Tooltip("꼬리가 들쭉날쭉한 정도 (0~1)")]
        public float Ragged;
        [Tooltip("뒤따르는 잔상 수")]
        public int GhostCount;
        [Tooltip("잔상 사이 거리 (m)")]
        public float GhostGap;
        [Tooltip("잔상 하나마다 옅어지는 비율 (0~1)")]
        public float GhostFade;
        [Tooltip("생길 때의 크기 비율 (1까지 커진다)")]
        public float PopScale;
        [Tooltip("다 커질 때까지 날아간 거리의 비율")]
        public float PopPortion;
        [Tooltip("사라지기 시작하는 마지막 거리의 비율")]
        public float FadePortion;
    }
}
