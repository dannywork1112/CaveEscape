using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>청소기 탱크 설정.</summary>
    [Serializable]
    public class VacuumTankSettings
    {
        [Tooltip("청소기에 담을 수 있는 조각 수")]
        [Range(100, 20000)] public int Capacity = 1000;
        [Tooltip("입구 앞에 모이는 반경 (m). 이 안에 들어온 조각은 가득 차 있으면 모여서 머물고, 자리가 있으면 줄어들며 들어간다")]
        [Range(0.3f, 2f)] public float HoldRadius = 0.9f;
        [Tooltip("가득 찬 뒤에도 계속 끌어당겨 입구에 모을지. 끄면 가득 찬 순간 더는 당기지 않는다")]
        public bool PullWhenFull = false;
    }
}
