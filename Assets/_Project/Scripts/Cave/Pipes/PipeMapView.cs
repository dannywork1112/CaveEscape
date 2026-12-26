using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>미니맵에 설치한 파이프를 그린다.</summary>
    public static class PipeMapView
    {
        static CavePipeRules Rules => GameData.Pipes;

        public static void Draw(Rect rect, IReadOnlyList<PipePad> pads)
        {
            // 설치된 파이프: 시작방에서 가장 먼 연결 방까지 이어 그린다
            int last = 1;
            foreach (PipePad pad in pads) if (pad.On && pad.Room > last) last = pad.Room;
            if (last <= 1 && !AnyOn(pads)) return;

            Color cyan = Rules.MapColor;
            for (int room = 0; room < last; room++)
                Line(CaveMinimap.ToMap(rect, CaveLayout.RoomWorld(room)), CaveMinimap.ToMap(rect, CaveLayout.RoomWorld(room + 1)), Rules.MapLineWidth, cyan);
            foreach (PipePad pad in pads)
                if (pad.On) CaveMinimap.Dot(CaveMinimap.ToMap(rect, (float3)pad.Center), Rules.MapDotSize, cyan);
        }

        static bool AnyOn(IReadOnlyList<PipePad> pads)
        {
            foreach (PipePad pad in pads) if (pad.On) return true;
            return false;
        }

        static void Line(Vector2 a, Vector2 b, float width, Color color)
        {
            Vector2 d = b - a;
            float length = d.magnitude;
            if (length < 1f) return;
            Matrix4x4 saved = GUI.matrix;
            Color old = GUI.color;
            PixelUi.Rotate(Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg, a);
            GUI.color = color;
            GUI.DrawTexture(new Rect(a.x, a.y - width * 0.5f, length, width), Texture2D.whiteTexture);
            GUI.color = old;
            GUI.matrix = saved;
        }
    }
}
