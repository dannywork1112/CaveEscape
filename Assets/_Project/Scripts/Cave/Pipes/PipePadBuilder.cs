using System.Collections.Generic;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>설치대 모양(테두리, 창살, 천장 파이프, 조명)을 만든다.</summary>
    public static class PipePadBuilder
    {
        static CavePipeRules Rules => GameData.Pipes;

        public static PipePad Build(int room, Transform parent, PipeMaterials materials)
        {
            Vector3 center = CaveDevices.PadCenter(room);
            CaveLayout.Room info = CaveLayout.Rooms[room];
            Vector3 roomCenter = (Vector3)CaveLayout.RoomWorld(room);
            float ceiling = CaveLayout.CeilingHeight(info, new Vector2(center.x - roomCenter.x, center.z - roomCenter.z).magnitude);

            var root = new GameObject($"PipePad{room}");
            root.transform.SetParent(parent, false);
            root.transform.position = center;

            var tinted = new List<Renderer>();
            float half = VoxelSell.HalfX;
            for (int side = -1; side <= 1; side += 2)
            {
                tinted.Add(AddPart(root.transform, PrimitiveType.Cube, new Vector3(side * (half + Rules.RimWidth * 0.5f), Rules.RimHeight * 0.5f, 0f), new Vector3(Rules.RimWidth, Rules.RimHeight, half * 2f + Rules.RimWidth * 2f), materials.Off));
                tinted.Add(AddPart(root.transform, PrimitiveType.Cube, new Vector3(0f, Rules.RimHeight * 0.5f, side * (half + Rules.RimWidth * 0.5f)), new Vector3(half * 2f, Rules.RimHeight, Rules.RimWidth), materials.Off));
            }

            AddPart(root.transform, PrimitiveType.Cube, new Vector3(0f, Rules.GrateHeight * 0.5f, 0f), new Vector3(half * 2f, Rules.GrateHeight, half * 2f), materials.Grate);

            // 천장으로 올라가는 파이프
            float height = ceiling + Rules.ColumnAboveCeiling;
            float diameter = Rules.ColumnDiameter;
            Vector3 columnAt = new Vector3(-half - Rules.ColumnGap, height * 0.5f, half + Rules.ColumnGap);
            tinted.Add(AddPart(root.transform, PrimitiveType.Cylinder, columnAt, new Vector3(diameter, height * 0.5f, diameter), materials.Off));
            for (int i = 0; i < Rules.BandCount; i++)
                tinted.Add(AddPart(root.transform, PrimitiveType.Cube, new Vector3(columnAt.x, Rules.BandStart + i * Rules.BandSpacing, columnAt.z), new Vector3(Rules.BandWidth, Rules.BandThickness, Rules.BandWidth), materials.Off));

            var lightObject = new GameObject("Glow");
            lightObject.transform.SetParent(root.transform, false);
            lightObject.transform.localPosition = new Vector3(0f, Rules.LightHeight, 0f);
            Light glow = lightObject.AddComponent<Light>();
            glow.type = LightType.Point;
            glow.range = Rules.LightRange;
            glow.intensity = Rules.LightIntensity;
            glow.color = Rules.LightColor;
            glow.shadows = LightShadows.None;
            glow.enabled = false;

            var marker = root.AddComponent<CavePadMarker>();
            marker.Room = room;
            marker.Tinted = tinted.ToArray();
            marker.Glow = glow;

            return new PipePad(room, center, tinted.ToArray(), glow);
        }

        static Renderer AddPart(Transform parent, PrimitiveType type, Vector3 localPosition, Vector3 scale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            if (Application.isPlaying) Object.Destroy(part.GetComponent<Collider>());
            else Object.DestroyImmediate(part.GetComponent<Collider>());
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = scale;
            Renderer renderer = part.GetComponent<Renderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return renderer;
        }
    }
}
