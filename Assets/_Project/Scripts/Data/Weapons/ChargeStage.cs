using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>충전 단계 하나. 여기 없는 타격 값은 무기 평타를 따른다.</summary>
    [Serializable]
    public struct ChargeStage
    {
        [Tooltip("게이지에 보이는 이름 (StringTable 키)")]
        public string NameKey;
        [Tooltip("이 단계가 되는 충전 시간 (초)")]
        public float Time;
        [Tooltip("이 단계에 들어설 때의 평타 대비 배율")]
        public float StartScale;
        [Tooltip("다음 단계 직전(마지막 단계는 최대 충전)의 평타 대비 배율")]
        public float EndScale;
        [Tooltip("타격이 맞을 때 화면이 멈추는 시간 (초)")]
        public float HitStop;
    }
}
