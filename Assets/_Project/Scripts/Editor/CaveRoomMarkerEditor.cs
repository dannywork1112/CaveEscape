using Unity.Mathematics;
using UnityEditor;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>방 마커를 Scene 뷰에 그리고, 반지름 핸들로 크기를 바꾸게 한다.</summary>
    [CustomEditor(typeof(CaveRoomMarker))]
    [CanEditMultipleObjects]
    public class CaveRoomMarkerEditor : Editor
    {
        static readonly Color[] TierLine =
        {
            Color.clear,
            new Color(0.75f, 0.55f, 0.3f), new Color(0.7f, 0.7f, 0.72f), new Color(0.4f, 0.5f, 0.8f), new Color(0.6f, 0.35f, 0.8f),
        };

        void OnSceneGUI()
        {
            var marker = (CaveRoomMarker)target;
            Vector3 center = Flat(marker.transform.position);

            EditorGUI.BeginChangeCheck();
            float radius = Handles.RadiusHandle(Quaternion.identity, center, marker.Radius);
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(marker, "방 크기");
                marker.Radius = Mathf.Max(1f, radius);
            }
        }

        [DrawGizmo(GizmoType.Selected | GizmoType.NonSelected | GizmoType.Pickable)]
        static void DrawMarker(CaveRoomMarker marker, GizmoType type)
        {
            Vector3 center = Flat(marker.transform.position);
            bool selected = (type & GizmoType.Selected) != 0;

            // 저장할 때 지도 가장자리 때문에 안쪽으로 밀리는 방은 빨갛게 표시한다.
            float halfX = CaveLayout.DesignDim.x * 0.5f * CaveLayout.DesignCell;
            float halfZ = CaveLayout.DesignDim.z * 0.5f * CaveLayout.DesignCell;
            float margin = (marker.Radius / CaveLayout.DesignCell * 1.2f + 2f) * CaveLayout.DesignCell;
            bool outside = Mathf.Abs(center.x) > halfX - margin || Mathf.Abs(center.z) > halfZ - margin;

            Handles.color = outside ? new Color(1f, 0.25f, 0.25f)
                          : selected ? new Color(1f, 0.9f, 0.3f) : new Color(0.3f, 0.9f, 1f, 0.9f);
            Handles.DrawWireDisc(center, Vector3.up, marker.Radius);
            Handles.DrawWireDisc(center, Vector3.up, 0.3f);
            Handles.Label(center + Vector3.up * 1.2f, $"방 {marker.Index}  반지름 {marker.Radius:0.#} m  높이 {marker.Height:0.#} m" + (outside ? "  (지도 가장자리 밖: 저장하면 안쪽으로 밀림)" : ""));

            // 지도 가장자리(0번 방 마커가 한 번만 그린다). 이 사각형 안에만 지형이 만들어진다.
            if (marker.Index == 0)
            {
                Handles.color = new Color(1f, 0.35f, 0.35f, 0.9f);
                Vector3 a = new Vector3(-halfX, 0.05f, -halfZ), b = new Vector3(halfX, 0.05f, -halfZ);
                Vector3 c = new Vector3(halfX, 0.05f, halfZ), d = new Vector3(-halfX, 0.05f, halfZ);
                Handles.DrawAAPolyLine(4f, a, b, c, d, a);
                Handles.Label(d + new Vector3(1f, 0f, -1f), $"지도 가장자리 {halfX * 2f:0} m x {halfZ * 2f:0} m");
            }

            // 시작방(0번)에서의 거리로 벽 종류가 정해진다. 경계는 노이즈로 구불거려서 약 ±5 m 흔들린다.
            if (marker.Index != 0 || !marker.ShowTierRings) return;

            for (int tier = 2; tier <= GameData.CaveTerrain.Tiers.Length; tier++)
            {
                WallTier wall = CaveLayout.Tier(tier);
                float radius = wall.StartDistance * CaveLayout.DesignCell;
                Color line = TierLine[Mathf.Min(tier, TierLine.Length - 1)];
                if (!selected) line.a = 0.6f; // 선택하지 않았을 때는 조금 흐리게
                Handles.color = line;
                Handles.DrawWireDisc(center, Vector3.up, radius);
                Handles.Label(center + new Vector3(radius, 0.2f, 0f), $"{wall.Name} 시작");
            }
        }

        static Vector3 Flat(Vector3 position) => new Vector3(position.x, 0.05f, position.z);
    }
}
