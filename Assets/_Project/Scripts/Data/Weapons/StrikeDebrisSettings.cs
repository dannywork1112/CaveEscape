using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>타격으로 생기는 조각 설정.</summary>
    [Serializable]
    public class StrikeDebrisSettings
    {
        [Tooltip("블록 한 변을 나누는 수. 1이면 블록 하나가 조각 하나")]
        [Range(1, 3)] public int PieceSplit = 1;
        [Range(0f, 10f)] public float Push = 3f;
        [Tooltip("때린 지점을 기준으로 조각이 좌우로 퍼지는 속도")]
        [Range(0f, 8f)] public float Spread = 2f;
        [Tooltip("조각을 위로 띄우는 속도")]
        [Range(0f, 8f)] public float Lift = 1.5f;
        [Tooltip("Push 방향. 0은 타격점에서 사방으로, 1은 맞은 면에서 바깥으로")]
        [Range(0f, 1f)] public float SurfaceBias = 0.7f;
        [Tooltip("조각마다 속도에 곱하는 배율의 최소")]
        [Range(0.1f, 1.5f)] public float SpeedMin = 0.6f;
        [Tooltip("조각마다 속도에 곱하는 배율의 최대")]
        [Range(0.5f, 3f)] public float SpeedMax = 1.4f;
        [Tooltip("조각마다 주는 회전 속도(rad/s)의 최소")]
        [Range(0f, 20f)] public float SpinMin = 1f;
        [Tooltip("조각마다 주는 회전 속도(rad/s)의 최대")]
        [Range(0f, 30f)] public float SpinMax = 8f;
    }
}
