using System.IO;
using Unity.Mathematics;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CaveEscape
{
    /// <summary>씬의 방 마커를 만들고, 마커 위치를 방 배치 파일로 저장한다.</summary>
    public static class CaveRoomLayoutTool
    {
        const string RootMarkers = "CaveRoomMarkers";
        const string RoomsFile = CaveEditorUtil.ResourcesFolder + "/CaveRooms.json";

        public static void MakeMarkers()
        {
            if (!CaveEditorUtil.CheckScene()) return;

            CaveLayout.Reload();
            CaveEditorUtil.Remove(RootMarkers);
            var root = new GameObject(RootMarkers);
            Undo.RegisterCreatedObjectUndo(root, "방 마커 만들기");

            for (int i = 0; i < CaveLayout.Rooms.Length; i++)
            {
                CaveLayout.Room room = CaveLayout.Rooms[i];
                var go = new GameObject($"Room {i:00}" + (i == 0 ? " 시작" : i == CaveLayout.ExitRoom ? " 출구" : " 단서 " + i));
                go.transform.SetParent(root.transform, false);
                go.transform.position = CaveLayout.CellToWorld(room.Center.x, room.Center.y);
                var marker = go.AddComponent<CaveRoomMarker>();
                marker.Index = i;
                marker.Radius = room.Radius * CaveLayout.DesignCell;
                marker.Height = room.Height * CaveLayout.DesignCell;
            }

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("방 마커를 만들었습니다. Scene 뷰에서 옮기고 반지름 핸들로 크기를 바꾼 뒤 '방 배치 저장'을 누르세요.");
        }

        public static void ResetRooms()
        {
            if (AssetDatabase.LoadAssetAtPath<TextAsset>(RoomsFile) != null) AssetDatabase.DeleteAsset(RoomsFile);
            CaveLayout.Reload();
            Debug.Log("방 배치를 코드의 기본값으로 되돌렸습니다. 마커를 다시 만들고 굽기를 다시 해 주세요.");
        }

        public static bool Save()
        {
            if (!CaveEditorUtil.NotPlaying()) return false;

            CaveRoomMarker[] markers = Object.FindObjectsByType<CaveRoomMarker>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            int count = CaveLayout.Rooms.Length;
            var rooms = new CaveLayout.Room[count];
            var seen = new bool[count];
            foreach (CaveRoomMarker marker in markers)
            {
                if (marker.Index < 0 || marker.Index >= count || seen[marker.Index])
                {
                    Debug.LogError($"방 마커 번호가 잘못되었거나 겹칩니다: {marker.name} (번호 {marker.Index})", marker);
                    return false;
                }

                seen[marker.Index] = true;
                Vector3 p = marker.transform.position;
                float x = p.x / CaveLayout.DesignCell + CaveLayout.DesignDim.x * 0.5f;
                float z = p.z / CaveLayout.DesignCell + CaveLayout.DesignDim.z * 0.5f;
                float radius = Mathf.Max(1f, marker.Radius) / CaveLayout.DesignCell;
                int height = Mathf.Clamp(Mathf.RoundToInt(marker.Height / CaveLayout.DesignCell), 4, CaveLayout.DesignDim.y - 5);

                // 격자 밖으로 나가지 않게 한다. 가장자리에는 바위 벽이 남도록 여유를 둔다.
                float margin = radius * 1.2f + 2f;
                float cx = Mathf.Clamp(x, margin, CaveLayout.DesignDim.x - margin);
                float cz = Mathf.Clamp(z, margin, CaveLayout.DesignDim.z - margin);
                if (!Mathf.Approximately(cx, x) || !Mathf.Approximately(cz, z))
                {
                    // 마커도 저장된 자리로 옮겨서, 화면의 원과 실제 방이 어긋나지 않게 한다.
                    Undo.RecordObject(marker.transform, "방 마커 안쪽으로 이동");
                    Vector3 moved = CaveLayout.CellToWorld(cx, cz);
                    marker.transform.position = new Vector3(moved.x, p.y, moved.z);
                    Debug.LogWarning($"{marker.name}이(가) 지도 가장자리에 너무 가까워 안쪽으로 옮겨 저장했습니다. (설계 칸 {x:0.#}, {z:0.#} → {cx:0.#}, {cz:0.#})", marker);
                }

                rooms[marker.Index] = new CaveLayout.Room { Center = new float2(cx, cz), Radius = radius, Height = height };
            }

            for (int i = 0; i < count; i++)
            {
                if (seen[i]) continue;
                Debug.LogError($"방 {i}번 마커가 없습니다. '방 마커 만들기'로 다시 만들어 주세요.");
                return false;
            }

            CaveEditorUtil.EnsureFolder("Assets/_Project", "Resources");
            File.WriteAllText(Path.Combine(Directory.GetCurrentDirectory(), RoomsFile), CaveLayout.ToJson(rooms));
            AssetDatabase.ImportAsset(RoomsFile);
            CaveLayout.Reload();
            Debug.Log($"방 배치를 저장했습니다: {RoomsFile}. 이제 지형, 장식, 설치대를 다시 만들어야 합니다.");
            CaveTerrainPreview.Refresh(); // 켜 둔 지형 미리 보기도 새 배치로 다시 그린다
            return true;
        }
    }
}
