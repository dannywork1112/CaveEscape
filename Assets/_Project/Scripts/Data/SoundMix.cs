using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>소리를 틀 때의 음량과 음높이.</summary>
    [Serializable]
    public struct SoundMix
    {
        public float Volume;
        public float Pitch;
    }
}
