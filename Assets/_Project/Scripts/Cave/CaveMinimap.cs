using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>동굴 미니맵. 가 본 곳의 지형과 단서·출구 위치를 그린다.</summary>
    public sealed class CaveMinimap
    {
        static CaveMarkerLook Look => GameData.MarkerLook;

        static int MapSliceY => (int)math.round(Look.SliceHeight / CaveLayout.Cell); // 미니맵이 보여 주는 높이

        readonly Texture2D _map;
        readonly Color32[] _mapPixels;
        readonly bool[] _seen;    // 플레이어가 가까이 가 본 칸 (미니맵에는 가 본 곳만 보인다)
        readonly byte[] _tier;    // 칸의 벽 종류 (미니맵 색 구분용)
        GUIStyle _small;

        public CaveMinimap(RuntimeResources resources)
        {
            int3 dim = CaveLayout.DimFor(CaveLayout.Cell);
            int w = dim.x, h = dim.z;
            _map = resources.Own(new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp });
            _mapPixels = new Color32[w * h];
            _tier = new byte[w * h];
            _seen = new bool[w * h];
            for (int z = 0; z < h; z++)
            for (int x = 0; x < w; x++)
                _tier[x + w * z] = (byte)CaveLayout.TierOf(new int3(x, MapSliceY, z), CaveLayout.Cell);
        }

        /// <summary>가 본 곳 기록을 지운다. 화면은 다음 <see cref="Refresh"/>에서 갱신된다.</summary>
        public void Clear() => System.Array.Clear(_seen, 0, _seen.Length);

        public void Refresh(EntityQuery gridQuery, float3 pf)
        {
            if (gridQuery.IsEmptyIgnoreFilter) return;
            VoxelGrid grid = gridQuery.GetSingleton<VoxelGrid>();
            if (!grid.Cells.IsCreated || grid.Shape != TerrainShape.Cave) return;

            int w = grid.Dim.x, h = grid.Dim.z;
            Color32 open = Look.OpenColor;
            Color32 rock = Look.UnseenColor;
            var tierRock = new Color32[GameData.CaveTerrain.Tiers.Length + 1];
            tierRock[0] = rock;
            for (int tier = 1; tier < tierRock.Length; tier++) tierRock[tier] = CaveLayout.Tier(tier).MapColor;
            // 플레이어 주변은 가 본 곳으로 표시한다
            float2 size = CaveLayout.WorldSize;
            int px = (int)((pf.x / size.x + 0.5f) * w), pz = (int)((pf.z / size.y + 0.5f) * h);
            int r = (int)(Look.RevealRadius / CaveLayout.Cell);
            for (int z = math.max(0, pz - r); z <= math.min(h - 1, pz + r); z++)
            for (int x = math.max(0, px - r); x <= math.min(w - 1, px + r); x++)
                if ((x - px) * (x - px) + (z - pz) * (z - pz) <= r * r) _seen[x + w * z] = true;

            for (int z = 0; z < h; z++)
            for (int x = 0; x < w; x++)
            {
                int i = x + w * z;
                _mapPixels[i] = !_seen[i] ? rock : (grid.IsSolid(new int3(x, MapSliceY, z)) ? tierRock[_tier[i]] : open);
            }

            _map.SetPixels32(_mapPixels);
            _map.Apply(false);
        }

        /// <summary>월드 위치를 미니맵 사각형 안의 화면 좌표로 바꾼다. 위쪽이 +z다.</summary>
        internal static Vector2 ToMap(Rect rect, float3 world)
        {
            float2 size = CaveLayout.WorldSize;
            float u = world.x / size.x + 0.5f;
            float v = world.z / size.y + 0.5f;
            return new Vector2(rect.x + u * rect.width, rect.yMax - v * rect.height);
        }

        internal static void Dot(Vector2 center, float size, Color color)
        {
            Color old = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(new Rect(center.x - size * 0.5f, center.y - size * 0.5f, size, size), Texture2D.whiteTexture);
            GUI.color = old;
        }

        void EnsureStyle()
        {
            if (_small != null) return;
            _small = new GUIStyle(GUI.skin.label) { fontSize = GameData.Layout.MapLabel.FontSize, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            _small.normal.textColor = GameData.Layout.MapLabel.Color;
        }

        public void Draw(int found, Vector3 feet, float yaw, CaveDevices pipes)
        {
            var rect = new Rect(PixelUi.ScreenWidth - Look.MapWidth - Look.MapMargin, Look.MapMargin, Look.MapWidth, Look.MapHeight);

            Color old = GUI.color;
            PixelUi.Panel(PixelUi.Inflate(rect, Look.MapFrame), PixelUi.EdgeDefault);
            GUI.color = Color.white;
            EnsureStyle();
            if (_map != null) GUI.DrawTexture(rect, _map, ScaleMode.StretchToFill);

            if (pipes != null) pipes.DrawMinimap(rect);

            MapLabelLayout label = GameData.Layout.MapLabel;

            // 얻은 단서는 초록 점, 다음 단서는 깜박이는 노란 점
            for (int n = 1; n <= found; n++)
                Dot(ToMap(rect, CaveLayout.RoomWorld(n)), Look.FoundDotSize, Look.FoundColor);

            if (found < CaveLayout.ClueCount)
            {
                // 정확한 위치가 아니라 대략 이 근처라는 표시만 한다
                Vector2 next = ToMap(rect, CaveLayout.RoomWorld(found + 1));
                float pulse = label.PulseBase + label.PulseRange * Mathf.Sin(Time.unscaledTime * Look.TargetPulseSpeed);
                Dot(next, Look.TargetSize + Look.TargetPulseSize * pulse, Look.Clue.MapRingColor);
                GUI.Label(new Rect(next - label.ClueSize * 0.5f, label.ClueSize), (found + 1).ToString(), _small);
            }
            else
            {
                Vector2 exit = ToMap(rect, CaveLayout.RoomWorld(CaveLayout.ExitRoom));
                float pulse = label.PulseBase + label.PulseRange * Mathf.Sin(Time.unscaledTime * Look.TargetPulseSpeed);
                Dot(exit, Look.TargetSize + Look.TargetPulseSize * pulse, Look.Exit.MapRingColor);
                GUI.Label(new Rect(exit - label.ExitSize * 0.5f, label.ExitSize), StringTable.Get(TextKey.StoryExitMapLabel), _small);
            }

            // 플레이어: 바라보는 쪽이 뾰족한 막대. 위쪽이 북쪽(+z)이다.
            Vector2 me = ToMap(rect, new float3(feet.x, 0f, feet.z));
            Matrix4x4 saved = GUI.matrix;
            PixelUi.Rotate(yaw, me);
            float mark = Look.PlayerMarkSize, half = mark * 0.5f;
            GUI.color = Look.PlayerColor;
            GUI.DrawTexture(new Rect(me.x - half, me.y - half, mark, mark * 2f), Texture2D.whiteTexture);
            GUI.color = Look.PlayerTipColor;
            GUI.DrawTexture(new Rect(me.x - half, me.y - half - mark, mark, mark), Texture2D.whiteTexture);
            GUI.matrix = saved;
            GUI.color = old;
        }
    }
}
