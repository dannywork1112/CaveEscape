using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>파이프 설치대 하나: 어느 방에 얼마를 내고 설치하는가.</summary>
    [Serializable]
    public struct PipeSite
    {
        [Tooltip("방 번호")]
        public int Room;
        [Tooltip("설치 비용 (원)")]
        public int Cost;
    }
}
