using Unity.Collections;
using Unity.Mathematics;

namespace CaveEscape
{
    /// <summary>
    /// 동굴 씬의 지형 설계도. 모든 좌표는 칸(cell) 단위이고, 가로(x)와 세로(z)는 격자 안의 연속 좌표다.
    /// 지도에서 위쪽이 +z, 오른쪽이 +x. 방 0번이 시작, 1~10번이 단서, 11번이 출구 끝방이다.
    /// 통로 가운데에 일부러 막아 둔 구간(잔해)이 있어서, 파고 지나가야 한다.
    /// </summary>
    public static class CaveLayout
    {
        static CaveTerrainRules Rules => GameData.CaveTerrain;

        /// <summary>설계도 칸 한 변 (m). 방 배치는 이 칸으로 적는다.</summary>
        public static float DesignCell => Rules.DesignCell;
        /// <summary>실제 격자의 칸 한 변 (m).</summary>
        public static float Cell => Rules.Cell;
        /// <summary>가로, 높이, 세로 (설계 칸).</summary>
        public static int3 DesignDim => new int3(Rules.DesignDim.x, Rules.DesignDim.y, Rules.DesignDim.z);
        /// <summary>단서 수. 방 목록에서 시작방과 출구를 뺀 수다.</summary>
        public static int ClueCount => Rules.DefaultRooms.Length - 2;

        /// <summary>설계(방 위치와 크기, 격자 크기)를 하나의 숫자로 줄인 값. 미리 만든 지형이 지금 설계와 같은지 비교한다.</summary>
        public static int Signature()
        {
            unchecked
            {
                int h = Rules.FillVersion;
                h = h * 31 + DesignDim.x;
                h = h * 31 + DesignDim.y;
                h = h * 31 + DesignDim.z;
                h = h * 31 + math.asint(Cell);
                h = h * 31 + math.asint(DesignCell);
                foreach (Room room in Rooms)
                {
                    h = h * 31 + math.asint(room.Center.x);
                    h = h * 31 + math.asint(room.Center.y);
                    h = h * 31 + math.asint(room.Radius);
                    h = h * 31 + room.Height;
                }

                return h;
            }
        }

        /// <summary>실제 칸 크기(m)에 맞는 격자 크기.</summary>
        public static int3 DimFor(float cell) => (int3)math.round((float3)DesignDim * DesignCell / cell);

        /// <summary>동굴 전체의 가로, 세로 크기 (m).</summary>
        public static float2 WorldSize => new float2(DesignDim.x, DesignDim.z) * DesignCell;

        /// <summary>설계 칸 기준의 방 하나.</summary>
        public struct Room
        {
            public float2 Center;
            public float Radius;
            public int Height;
        }

        static Room R(float x, float z, float radius, int height) =>
            new Room { Center = new float2(x, z), Radius = radius, Height = height };

        // 씬의 방 마커로 위치를 바꾸고 저장하면 Resources/CaveRooms.json이 지형 에셋의 기본 배치를 대신한다.
        static Room[] DefaultRooms()
        {
            RoomData[] source = Rules.DefaultRooms;
            var rooms = new Room[source.Length];
            for (int i = 0; i < rooms.Length; i++) rooms[i] = R(source[i].x, source[i].z, source[i].radius, source[i].height);
            return rooms;
        }

        public const string RoomsResource = "CaveRooms";
        static Room[] _rooms;

        /// <summary>방 목록. Resources/CaveRooms.json이 있고 방 수가 맞으면 그것을, 아니면 지형 에셋의 기본값을 쓴다.</summary>
        public static Room[] Rooms => _rooms ?? (_rooms = LoadRooms());

        /// <summary>방 목록을 다시 읽게 한다. 방 배치 파일을 바꾼 직후에 부른다.</summary>
        public static void Reload()
        {
            _rooms = null;
        }

        /// <summary>방 배치 파일(JSON)에 저장하는 방 하나.</summary>
        [System.Serializable]
        public class RoomData
        {
            public float x, z, radius;
            public int height;
        }

        /// <summary>방 배치 파일(JSON)의 최상위 묶음.</summary>
        [System.Serializable]
        public class RoomList
        {
            public RoomData[] rooms;
        }

        /// <summary>방 목록을 파일에 저장할 글자로 바꾼다.</summary>
        public static string ToJson(Room[] rooms)
        {
            var list = new RoomList { rooms = new RoomData[rooms.Length] };
            for (int i = 0; i < rooms.Length; i++)
                list.rooms[i] = new RoomData { x = rooms[i].Center.x, z = rooms[i].Center.y, radius = rooms[i].Radius, height = rooms[i].Height };
            return UnityEngine.JsonUtility.ToJson(list, true);
        }

        /// <summary>진단용: 방 12개의 중심을 한 줄로 적는다.</summary>
        public static string Describe(Room[] rooms)
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < rooms.Length; i++)
                sb.Append($"[{i}]({rooms[i].Center.x:0.#},{rooms[i].Center.y:0.#}) ");
            return sb.ToString();
        }

        static Room[] LoadRooms()
        {
            string text = null;
            UnityEngine.TextAsset asset = UnityEngine.Resources.Load<UnityEngine.TextAsset>(RoomsResource);
            if (asset != null) text = asset.text;
#if UNITY_EDITOR
            // 서브씬을 굽는 별도 작업 프로세스에서는 Resources를 못 읽으므로 파일을 직접 읽는다.
            if (text == null)
            {
                string path = System.IO.Path.Combine(UnityEngine.Application.dataPath, "_Project/Resources/CaveRooms.json");
                if (System.IO.File.Exists(path)) text = System.IO.File.ReadAllText(path);
            }
#endif
            if (text == null)
            {
                UnityEngine.Debug.Log("동굴 방 배치: Resources/CaveRooms.json이 없어 지형 에셋의 기본 배치를 씁니다.");
                return DefaultRooms();
            }

            try
            {
                RoomList list = UnityEngine.JsonUtility.FromJson<RoomList>(text);
                if (list == null || list.rooms == null || list.rooms.Length != Rules.DefaultRooms.Length)
                {
                    UnityEngine.Debug.LogWarning("CaveRooms 파일의 방 수가 맞지 않아 기본 배치를 씁니다.");
                    return DefaultRooms();
                }

                var rooms = new Room[list.rooms.Length];
                for (int i = 0; i < rooms.Length; i++)
                    rooms[i] = R(list.rooms[i].x, list.rooms[i].z, list.rooms[i].radius, list.rooms[i].height);
                UnityEngine.Debug.Log($"동굴 방 배치: Resources/CaveRooms.json을 읽었습니다. {Describe(rooms)}");
                return rooms;
            }
            catch (System.Exception e)
            {
                UnityEngine.Debug.LogWarning("CaveRooms 파일을 읽지 못해 기본 배치를 씁니다: " + e.Message);
                return DefaultRooms();
            }
        }

        public static int ExitRoom => Rooms.Length - 1;

        /// <summary>설계 좌표(연속)를 월드 좌표로 바꾼다. 격자 원점은 가운데다.</summary>
        public static float3 CellToWorld(float x, float z) =>
            new float3((x - DesignDim.x * 0.5f) * DesignCell, 0f, (z - DesignDim.z * 0.5f) * DesignCell);

        /// <summary>방 안에서 중심으로부터 distance(m) 떨어진 곳의 천장 높이(m). 가장자리로 갈수록 낮아진다.</summary>
        public static float CeilingHeight(Room room, float distance)
        {
            float edge = distance / (room.Radius * DesignCell);
            return math.max(Rules.MinRoomHeight, room.Height - (int)(Rules.DomeDrop * edge * edge)) * DesignCell;
        }

        public static float3 RoomWorld(int room) => CellToWorld(Rooms[room].Center.x, Rooms[room].Center.y);

        // 벽의 단단함
        // 시작방에서 멀수록 단단하다. 경계는 노이즈로 구불구불하게 흐린다.

        /// <summary>벽 종류별 색.</summary>
        public static float3 TierColor(int tier)
        {
            UnityEngine.Color color = Tier(tier).Color;
            return new float3(color.r, color.g, color.b);
        }

        /// <summary>벽 종류(1부터)의 설정.</summary>
        public static WallTier Tier(int tier) => Rules.Tiers[math.clamp(tier, 1, Rules.Tiers.Length) - 1];

        /// <summary>이 벽 종류를 깨는 데 필요한 타격 강도.</summary>
        public static float Require(int tier) => Tier(tier).RequiredStrength;

        /// <summary>칸이 어떤 벽인가(1부터). 높이와는 상관없다.</summary>
        public static int TierOf(int3 c, float cell)
        {
            CaveTerrainRules rules = Rules;
            float2 p = new float2(c.x + 0.5f, c.z + 0.5f) * (cell / rules.DesignCell);
            float d = math.length(p - Rooms[0].Center) + noise.snoise(p * rules.TierNoiseFrequency + rules.TierNoiseSeed) * rules.TierNoiseAmplitude;
            for (int i = rules.Tiers.Length - 1; i > 0; i--)
                if (d >= rules.Tiers[i].StartDistance) return i + 1;
            return 1;
        }

        /// <summary>플레이어가 시작하는 자리.</summary>
        public static float3 Spawn => CellToWorld(Rooms[0].Center.x, Rooms[0].Center.y + Rules.SpawnOffsetZ);

        /// <summary>분쇄기 자리.</summary>
        public static float3 CrusherCenter => CellToWorld(Rooms[0].Center.x, Rooms[0].Center.y + Rules.CrusherOffsetZ);

        // 지형 채우기

        /// <summary>격자를 전부 채운 뒤 방을 파낸다. 0이 빈칸, 1이 블록. cell은 실제 칸 크기(m)다.</summary>
        public static void Fill(NativeArray<byte> grid, int3 dim, float cell)
        {
            for (int i = 0; i < grid.Length; i++) grid[i] = 1;

            float scale = DesignCell / cell; // 설계 칸 하나가 실제 칸 몇 개인가
            // 방 사이 통로는 파지 않는다. 방은 암반 속에 따로 있고, 플레이어가 파서 찾아간다.
            for (int k = 0; k < Rooms.Length; k++) CarveRoom(grid, dim, scale, k);
        }

        static void CarveRoom(NativeArray<byte> grid, int3 dim, float scale, int id)
        {
            CaveTerrainRules rules = Rules;
            Room room = Rooms[id];
            float reach = math.ceil(room.Radius * (1f + rules.RoomEdgeNoise * 2f)) + 1f;
            int x0 = math.max(0, (int)((room.Center.x - reach) * scale)), x1 = math.min(dim.x - 1, (int)((room.Center.x + reach) * scale));
            int z0 = math.max(0, (int)((room.Center.y - reach) * scale)), z1 = math.min(dim.z - 1, (int)((room.Center.y + reach) * scale));
            int reserve = (int)math.ceil(rules.CeilingReserve * scale);

            for (int z = z0; z <= z1; z++)
            for (int x = x0; x <= x1; x++)
            {
                float2 p = new float2(x + 0.5f, z + 0.5f) / scale; // 설계 좌표
                float radius = room.Radius * (1f + rules.RoomEdgeNoise * noise.snoise(p * rules.RoomEdgeFrequency + id * rules.RoomNoiseSeed));
                float d = math.length(p - room.Center);
                if (d > radius) continue;

                float edge = d / radius;
                int top = math.max(rules.MinRoomHeight, room.Height - (int)(rules.DomeDrop * edge * edge)); // 가장자리는 낮은 돔 모양
                Clear(grid, dim, scale, x, z, top, reserve);
            }
        }

        static void Clear(NativeArray<byte> grid, int3 dim, float scale, int x, int z, int top, int reserve)
        {
            int height = math.min((int)math.ceil(top * scale), dim.y - reserve); // 천장은 항상 남긴다
            for (int y = 0; y < height; y++) grid[x + dim.x * (z + dim.z * y)] = 0;
        }
    }
}
