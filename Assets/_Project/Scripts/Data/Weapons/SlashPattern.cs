using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>마무리 검기의 모양 하나. 각도마다 한 획씩 동시에 나간다.</summary>
    [Serializable]
    public struct SlashPattern
    {
        [Tooltip("획의 각도 (도). 0은 ㅡ, 90은 ㅣ, 45는 /, -45는 \\")]
        public float[] Angles;
    }
}
