using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>빨려 들어오는 조각이 줄어드는 설정.</summary>
    [Serializable]
    public class VacuumShrinkSettings
    {
        [Tooltip("노즐까지 이 거리(m) 안으로 들어오면 줄기 시작한다. 이보다 가까이서 잡힌 조각은 잡힌 거리부터 줄어든다")]
        [Range(0.3f, 20f)] public float StartDistance = 3f;
        [Tooltip("노즐에 도착할 때의 크기 비율")]
        [Range(0.1f, 1f)] public float EndScale = 0.8f;
        [Tooltip("줄어드는 모양. 가로: 진행(0 시작, 1 도착), 세로: 줄어든 정도(0 그대로, 1 최종 크기)")]
        public AnimationCurve Ease = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        [Tooltip("노즐 입구에서 이 거리(m) 안으로 들어온 조각은 도착으로 보고 없앤다")]
        [Range(0.05f, 1f)] public float ArriveDistance = 0.25f;
    }
}
