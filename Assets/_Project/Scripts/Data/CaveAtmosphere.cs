using UnityEngine;

namespace CaveEscape
{
    /// <summary>동굴의 어둠, 안개, 손전등.</summary>
    [CreateAssetMenu(menuName = "CaveEscape/Cave Atmosphere", fileName = "CaveAtmosphere")]
    public sealed class CaveAtmosphere : ScriptableObject
    {
        [Tooltip("주변광 위")]
        public Color AmbientSky;
        [Tooltip("주변광 옆")]
        public Color AmbientEquator;
        [Tooltip("주변광 아래")]
        public Color AmbientGround;
        [Tooltip("안개와 배경색")]
        public Color FogColor;
        public float FogDensity;
        [Tooltip("햇빛 세기")]
        public float SunIntensity;
        [Tooltip("손전등")]
        public Color HeadColor;
        public Vector3 HeadOffset;
        public float HeadRange;
        public float HeadAngle;
        public float HeadInnerAngle;
        public float HeadIntensity;
        [Tooltip("보조 빛")]
        public Color FillColor;
        public Vector3 FillOffset;
        public float FillRange;
        public float FillIntensity;
        [Tooltip("이 거리(m)보다 가까운 벽을 보면 빛을 줄인다")]
        public float FullLightDistance;
        [Tooltip("벽에 붙었을 때의 밝기 비율")]
        public float MinLightScale;
        public float MinFillScale;
        [Tooltip("밝기가 따라가는 속도")]
        public float LightAdaptSpeed;
        [Tooltip("벽 거리를 재는 방향의 벌어짐")]
        public float ProbeSpread;
    }
}
