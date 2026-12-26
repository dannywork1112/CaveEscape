using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>방 하나의 장식(색 조명, 수정, 석순, 종유석)을 만든다. 같은 방 번호면 항상 같은 모양이 나온다.</summary>
    public sealed class CaveRoomBuilder
    {
        static CaveDecorRules Rules => GameData.Decor;

        readonly Mesh _thin, _crystal, _rock; // 뿔 모양: 천장 수정, 바닥 수정, 바위
        readonly DecorMaterials _materials;
        readonly List<HangingDecor> _hanging;
        readonly bool _baking;

        public CaveRoomBuilder(Mesh thin, Mesh crystal, Mesh rock, DecorMaterials materials, List<HangingDecor> hanging, bool baking)
        {
            _thin = thin;
            _crystal = crystal;
            _rock = rock;
            _materials = materials;
            _hanging = hanging;
            _baking = baking;
        }

        public RoomDecor Build(int id, Transform parent)
        {
            CaveLayout.Room room = CaveLayout.Rooms[id];
            Vector3 center = (Vector3)CaveLayout.RoomWorld(id);
            int tier = TierAt(room.Center);
            Color glow = id == CaveLayout.ExitRoom ? Rules.ExitGlow : CaveLayout.Tier(tier).GlowColor;
            float3 tc = CaveLayout.TierColor(tier);
            Color rock = Color.Lerp(new Color(tc.x, tc.y, tc.z), Rules.RockShadeColor, Rules.RockShade);

            var root = new GameObject($"Decor{id}");
            root.transform.SetParent(parent, false);
            if (_baking)
            {
                var marker = root.AddComponent<CaveRoomDecor>();
                marker.Room = id;
                marker.Center = center;
            }

            var rng = new System.Random(Rules.Seed + id * Rules.SeedStep);
            float reach = room.Radius * CaveLayout.DesignCell * Rules.ReachRatio; // 방 가장자리 노이즈를 피해 안쪽에만 놓는다

            // 방 한가운데 위의 색 조명
            var lightObject = new GameObject("RoomLight");
            lightObject.transform.SetParent(root.transform, false);
            lightObject.transform.position = center + Vector3.up * Rules.LightHeight;
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = glow;
            light.range = reach + Rules.LightRangeExtra;
            light.intensity = Rules.LightIntensity;
            light.shadows = LightShadows.None;

            AddCrystals(root.transform, id, center, room.Radius, reach, glow, rng);
            AddStalagmites(root.transform, id, center, room.Radius, reach, rock, rng);
            AddStalactites(root.transform, id, room, center, reach, rock, rng);
            AddCeilingCrystals(root.transform, id, room, center, reach, glow, rng);
            return new RoomDecor(root, center, light);
        }

        void AddCrystals(Transform root, int id, Vector3 center, float radius, float reach, Color glow, System.Random rng)
        {
            // 바닥의 빛나는 수정 무리
            int clusters = (int)Rules.Crystals.Base + (int)(radius * Rules.Crystals.PerRadius);
            for (int i = 0; i < clusters; i++)
            {
                Vector3 at = Around(center, reach * (Rules.Crystals.Distance.x + (float)rng.NextDouble() * Rules.Crystals.Distance.y), rng);
                if (CaveDevices.NearPad(id, at)) continue;
                int count = Rules.Crystals.Min + rng.Next(Rules.Crystals.Extra);
                for (int k = 0; k < count; k++)
                {
                    float height = k == 0 ? Rules.Crystals.MainHeight.x + (float)rng.NextDouble() * Rules.Crystals.MainHeight.y : Rules.Crystals.SideHeight.x + (float)rng.NextDouble() * Rules.Crystals.SideHeight.y;
                    float width = Rules.Crystals.Width.x + (float)rng.NextDouble() * Rules.Crystals.Width.y;
                    Vector3 p = at + new Vector3((float)rng.NextDouble() - 0.5f, 0f, (float)rng.NextDouble() - 0.5f) * Rules.Crystals.Spread;
                    Quaternion tilt = Quaternion.Euler((float)(rng.NextDouble() - 0.5) * Rules.Crystals.Tilt, (float)rng.NextDouble() * 360f, (float)(rng.NextDouble() - 0.5) * Rules.Crystals.Tilt);
                    Place(root, _crystal, _materials.Crystal(glow), p, tilt, new Vector3(width, height, width));
                }
            }
        }

        void AddStalagmites(Transform root, int id, Vector3 center, float radius, float reach, Color rock, System.Random rng)
        {
            // 바닥 석순
            for (int i = 0; i < Rules.Stalagmites.CountFor(radius); i++)
            {
                Vector3 p = Around(center, reach * (Rules.Stalagmites.Distance.x + (float)rng.NextDouble() * Rules.Stalagmites.Distance.y), rng);
                if (CaveDevices.NearPad(id, p)) continue;
                float height = Rules.Stalagmites.Height.x + (float)rng.NextDouble() * Rules.Stalagmites.Height.y;
                float width = Rules.Stalagmites.Width.x + (float)rng.NextDouble() * Rules.Stalagmites.Width.y;
                Place(root, _rock, _materials.Rock(rock), p, Quaternion.Euler(0f, (float)rng.NextDouble() * 360f, 0f), new Vector3(width, height, width));
            }
        }

        void AddStalactites(Transform root, int id, CaveLayout.Room room, Vector3 center, float reach, Color rock, System.Random rng)
        {
            // 천장 종유석
            for (int i = 0; i < Rules.Stalactites.CountFor(room.Radius); i++)
            {
                Vector3 flat = Around(center, reach * (Rules.Stalactites.Distance.x + (float)rng.NextDouble() * Rules.Stalactites.Distance.y), rng);
                if (CaveDevices.NearPad(id, flat)) continue;
                float ceiling = CaveLayout.CeilingHeight(room, new Vector2(flat.x - center.x, flat.z - center.z).magnitude);
                float length = Rules.Stalactites.Height.x + (float)rng.NextDouble() * Rules.Stalactites.Height.y;
                float width = Rules.Stalactites.Width.x + (float)rng.NextDouble() * Rules.Stalactites.Width.y;
                var p = new Vector3(flat.x, ceiling + Rules.HangOverlap, flat.z);
                GameObject spike = Place(root, _rock, _materials.Rock(rock), p, Quaternion.Euler(180f, (float)rng.NextDouble() * 360f, 0f), new Vector3(width, length, width));
                Hang(spike, p);
            }
        }

        void AddCeilingCrystals(Transform root, int id, CaveLayout.Room room, Vector3 center, float reach, Color glow, System.Random rng)
        {
            // 천장에 박힌 수정 몇 개
            for (int i = 0; i < Rules.CeilingCrystals.CountFor(room.Radius); i++)
            {
                Vector3 flat = Around(center, reach * (Rules.CeilingCrystals.Distance.x + (float)rng.NextDouble() * Rules.CeilingCrystals.Distance.y), rng);
                if (CaveDevices.NearPad(id, flat)) continue;
                float ceiling = CaveLayout.CeilingHeight(room, new Vector2(flat.x - center.x, flat.z - center.z).magnitude);
                var p = new Vector3(flat.x, ceiling + Rules.HangOverlap, flat.z);
                float height = Rules.CeilingCrystals.Height.x + (float)rng.NextDouble() * Rules.CeilingCrystals.Height.y;
                GameObject crystal = Place(root, _thin, _materials.Crystal(glow), p, Quaternion.Euler(180f + (float)(rng.NextDouble() - 0.5) * Rules.CeilingCrystals.Tilt, (float)rng.NextDouble() * 360f, 0f), new Vector3(Rules.CeilingCrystals.Width.x, height, Rules.CeilingCrystals.Width.x));
                Hang(crystal, p);
            }
        }

        // 굽는 중에는 표시만 해 두고, 실행 중에는 천장을 파낼 때 지울 목록에 넣는다.
        void Hang(GameObject target, Vector3 attach)
        {
            if (_baking) target.AddComponent<CaveHanging>();
            else _hanging.Add(new HangingDecor(target, attach + Vector3.up * Rules.AnchorHeight));
        }

        int TierAt(float2 designCenter)
        {
            float k = CaveLayout.DesignCell / CaveLayout.Cell;
            return CaveLayout.TierOf(new int3((int)(designCenter.x * k), 2, (int)(designCenter.y * k)), CaveLayout.Cell);
        }

        static Vector3 Around(Vector3 center, float distance, System.Random rng)
        {
            float angle = (float)rng.NextDouble() * Mathf.PI * 2f;
            return center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * distance;
        }

        static GameObject Place(Transform parent, Mesh mesh, Material material, Vector3 position, Quaternion rotation, Vector3 scale)
        {
            var go = new GameObject("Deco");
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(position, rotation);
            go.transform.localScale = scale;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return go;
        }
    }
}
