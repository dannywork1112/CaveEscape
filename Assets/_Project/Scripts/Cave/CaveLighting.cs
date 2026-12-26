using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>동굴의 어둠과 손전등. 벽이 가까우면 손전등을 줄인다.</summary>
    public sealed class CaveLighting
    {
        static CaveAtmosphere Mood => GameData.Atmosphere;

        Light _headLight, _fillLight;
        float _lightScale = 1f;

        public void Setup()
        {
            // 위는 푸르스름하고 바닥은 따뜻하게. 평평한 단색보다 입체감이 산다.
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Mood.AmbientSky;
            RenderSettings.ambientEquatorColor = Mood.AmbientEquator;
            RenderSettings.ambientGroundColor = Mood.AmbientGround;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = Mood.FogColor;
            RenderSettings.fogDensity = Mood.FogDensity;

            foreach (Light light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
                if (light.type == LightType.Directional) light.intensity = Mood.SunIntensity; // 동굴 속이라 햇빛은 거의 없다

            Camera camera = Camera.main;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Mood.FogColor;

            var lamp = new GameObject("Headlamp");
            lamp.transform.SetParent(camera.transform, false);
            lamp.transform.localPosition = Mood.HeadOffset;
            Light head = lamp.AddComponent<Light>();
            head.type = LightType.Spot;
            head.range = Mood.HeadRange;
            head.spotAngle = Mood.HeadAngle;
            head.innerSpotAngle = Mood.HeadInnerAngle;
            head.intensity = Mood.HeadIntensity;
            _headLight = head;
            head.color = Mood.HeadColor;
            head.shadows = LightShadows.None;

            // 가까운 곳을 은은하게 채우는 보조 빛
            var fillObject = new GameObject("HeadlampFill");
            fillObject.transform.SetParent(camera.transform, false);
            fillObject.transform.localPosition = Mood.FillOffset;
            Light fill = fillObject.AddComponent<Light>();
            fill.type = LightType.Point;
            fill.range = Mood.FillRange;
            fill.intensity = Mood.FillIntensity;
            _fillLight = fill;
            fill.color = Mood.FillColor;
            fill.shadows = LightShadows.None;
        }

        /// <summary>빛은 거리의 제곱에 반비례해 세지므로 벽이 가까우면 줄인다. 다만 거리에 비례해서만 줄여, 가까운 벽은 조금 더 밝게 보이게 둔다.</summary>
        public void Adapt(EntityQuery gridQuery)
        {
            Camera camera = Camera.main;
            if (_headLight == null || camera == null || gridQuery.IsEmptyIgnoreFilter) return;
            VoxelGrid grid = gridQuery.GetSingleton<VoxelGrid>();
            if (!grid.Cells.IsCreated) return;

            // 가운데와 그 둘레를 살펴 가장 가까운 벽까지의 거리를 쓴다
            float nearest = Mood.FullLightDistance;
            Transform view = camera.transform;
            for (int i = 0; i < 5; i++)
            {
                Vector3 offset = i == 0 ? Vector3.zero : i == 1 ? view.right : i == 2 ? -view.right : i == 3 ? view.up : -view.up;
                float3 direction = math.normalizesafe((float3)(view.forward + offset * Mood.ProbeSpread));
                if (grid.Raycast(view.position, direction, nearest, out float3 point, out _, out _))
                    nearest = math.min(nearest, math.distance(point, (float3)view.position));
            }

            float ratio = nearest / Mood.FullLightDistance;
            float target = math.clamp(ratio, Mood.MinLightScale, 1f);
            _lightScale = Mathf.Lerp(_lightScale, target, 1f - Mathf.Exp(-Mood.LightAdaptSpeed * Time.unscaledDeltaTime));
            _headLight.intensity = Mood.HeadIntensity * _lightScale;
            _fillLight.intensity = Mood.FillIntensity * math.max(_lightScale, Mood.MinFillScale);
        }
    }
}
