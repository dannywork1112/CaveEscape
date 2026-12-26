using UnityEngine;

namespace CaveEscape
{
    /// <summary>손에 든 무기의 3D 모델과 놓는 자세. 프리팹이 없으면 상자 부품만 쓴다.</summary>
    [System.Serializable]
    public sealed class WeaponModelSetting
    {
        [Tooltip("무기 모델 프리팹")]
        public GameObject Prefab;
        [Tooltip("지정하면 프리팹의 재질 대신 쓴다 (URP용)")]
        public Material Material;
        [Tooltip("손 위치 기준의 위치")]
        public Vector3 Position;
        [Tooltip("회전 (도)")]
        public Vector3 Rotation;
        [Tooltip("크기 배율")]
        public float Scale = 1f;
        [Tooltip("버프 중에 모델이 빛난다")]
        public bool Glows;
        [Tooltip("빛과 도는 조각의 중심 (손 위치 기준)")]
        public Vector3 GlowCenter;
    }
}
