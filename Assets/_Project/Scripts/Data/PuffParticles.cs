using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>입구 주변 연기.</summary>
    [Serializable]
    public struct PuffParticles
    {
        public ParticleLayer Layer;
        [Tooltip("이보다 가까우면 만들지 않음")]
        public float HideDistance;
        [Tooltip("이보다 가까우면 옅게")]
        public float FadeDistance;
    }
}
