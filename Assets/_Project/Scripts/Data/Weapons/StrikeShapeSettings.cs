using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>타격 범위의 모양 설정.</summary>
    [Serializable]
    public class StrikeShapeSettings
    {
        public StrikeShape Type = StrikeShape.Capsule;
        [Tooltip("기준 타일에서 옆으로 퍼지는 반지름 (m)")]
        [Range(0.1f, 6f)] public float Radius = 1.8f;
        [Tooltip("기준 타일에서 시선 방향으로 파고드는 깊이 (m). 끝은 둥글게 마무리된다")]
        [Range(0.1f, 6f)] public float Depth = 1.8f;
        [Tooltip("기준 타일에서 카메라 쪽으로 열려 있는 길이 (m)")]
        [Range(0f, 10f)] public float FrontReach = 2f;
        [Tooltip("한 층에서 깨는 블록 개수. 조준점에 가까운 순서로 정확히 이 개수를 고른다. 0이면 위의 반지름·깊이 모양을 쓴다. 블록 한 칸은 0.25m")]
        [Range(0, 49)] public int Blocks = 0;
        [Tooltip("때린 면에서 안쪽으로 파고드는 층 수 (블록 개수를 쓸 때만)")]
        [Range(1, 8)] public int Layers = 1;
    }
}
