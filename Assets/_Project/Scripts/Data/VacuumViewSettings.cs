using UnityEngine;

namespace CaveEscape
{
    /// <summary>청소기의 화면 표현 값. 능력치는 <see cref="VacuumProfile"/>에 있다.</summary>
    [System.Serializable]
    public class VacuumViewSettings
    {
        [Tooltip("카메라 기준 청소기 입구 위치")]
        public Vector3 NozzleLocal = new Vector3(0.2f, -0.22f, 0.8f);
        [Tooltip("입구 끝에서 머리 모델을 뒤로 물리는 거리 (m)")]
        [Range(0f, 0.6f)] public float HeadSetback = 0.15f;
        [Tooltip("청소기 머리에 더하는 회전 (도)")]
        public Vector3 HeadTilt = Vector3.zero;
        [Tooltip("지형을 따라가지 않을 때 입구가 향하는 조준선 위의 점까지 거리 (m)")]
        [Range(1f, 30f)] public float AimDistanceFixed = 5f;
        [Tooltip("켜면 조준선이 닿는 지형까지의 거리를 따라간다")]
        public bool AimAtTerrain;
        [Tooltip("디버그 범위 표시 중 범위 안 조각의 윤곽선도 그린다")]
        public bool OutlineBoxesInRange = true;
    }
}
