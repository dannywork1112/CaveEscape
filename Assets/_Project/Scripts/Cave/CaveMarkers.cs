using Unity.Mathematics;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>지금 찾을 단서와 출구의 표시물.</summary>
    public sealed class CaveMarkers
    {
        static CaveMarkerLook Look => GameData.MarkerLook;
        static CaveConfig Config => GameData.Cave;

        readonly RuntimeResources _resources;
        readonly GameObject _exit;
        GameObject _clue;

        public CaveMarkers(RuntimeResources resources)
        {
            _resources = resources;
            _exit = BuildMarker("Exit", CaveLayout.RoomWorld(CaveLayout.ExitRoom), Look.Exit.Color, Look.Exit.Size, Look.Exit.PillarHeight);
            _exit.SetActive(false);
        }

        public void ShowClue(int number)
        {
            if (_clue != null) Object.Destroy(_clue);
            _clue = null;
            if (number > CaveLayout.ClueCount) return;

            _clue = BuildMarker($"Clue{number}", CaveLayout.RoomWorld(number), Look.Clue.Color, Look.Clue.Size, Look.Clue.PillarHeight);
        }

        public void ShowExit(bool show) => _exit.SetActive(show);

        /// <summary>발밑 위치에서 단서를 조사할 수 있는가.</summary>
        public bool CanInspect(Vector3 feet) => _clue != null && Near(feet, _clue.transform.position, Config.ClueReach);

        /// <summary>수평 거리 reach 안이고 높이 차가 허용 범위인가.</summary>
        public static bool Near(Vector3 feet, Vector3 target, float reach)
        {
            Vector3 offset = target - feet;
            if (Mathf.Abs(offset.y) > Config.HeightTolerance) return false;
            offset.y = 0f;
            return offset.sqrMagnitude <= reach * reach;
        }

        public void Spin()
        {
            float angle = Time.time * Look.SpinSpeed;
            Spin(_clue, angle);
            Spin(_exit, angle);
        }

        static void Spin(GameObject marker, float angle)
        {
            if (marker == null || !marker.activeSelf) return;
            Transform gem = marker.transform.Find("Gem");
            if (gem == null) return;
            gem.localRotation = Quaternion.Euler(Look.GemTilt, angle, 0f);
            gem.localPosition = new Vector3(0f, Look.GemHeight + Mathf.Sin(Time.time * Look.BobSpeed) * Look.BobHeight, 0f);
        }

        GameObject BuildMarker(string markerName, float3 position, Color color, float width, float height)
        {
            var root = new GameObject(markerName);
            root.transform.position = (Vector3)position;

            Transform pillar = PrimitiveParts.Box(root.transform, new Vector3(0f, height * 0.5f, 0f), new Vector3(Look.PillarWidth, height, Look.PillarWidth), color, _resources);
            Glow(pillar, color);

            Transform gem = PrimitiveParts.Box(root.transform, new Vector3(0f, Look.GemHeight, 0f), Vector3.one * width, color, _resources);
            gem.name = "Gem";
            gem.localRotation = Quaternion.Euler(Look.GemTilt, Look.GemYaw, 0f);
            Glow(gem, color);

            var lightObject = new GameObject("Glow");
            lightObject.transform.SetParent(root.transform, false);
            lightObject.transform.localPosition = new Vector3(0f, Look.GlowHeight, 0f);
            Light glow = lightObject.AddComponent<Light>();
            glow.type = LightType.Point;
            glow.range = Look.GlowRange;
            glow.intensity = Look.GlowIntensity;
            glow.color = color;
            glow.shadows = LightShadows.None;
            return root;
        }

        static void Glow(Transform target, Color color)
        {
            Material material = target.GetComponent<Renderer>().sharedMaterial;
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * Look.Emission);
        }
    }
}
