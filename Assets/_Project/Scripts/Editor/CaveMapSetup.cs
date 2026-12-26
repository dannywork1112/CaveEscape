using UnityEditor;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 메뉴 Tools > Cave Escape > 동굴 맵. 동굴 지형과 장식, 파이프 설치대를 실행하기 전에 미리 만든다.
    /// 지형은 Resources/CaveMap.bytes 파일로 저장되고, 장식과 설치대는 열려 있는 씬에 오브젝트로 배치된다.
    /// 배치한 뒤에는 씬에서 위치나 조명을 손으로 고쳐도 된다. 실행할 때 씬에 배치된 것이 있으면 그것을 쓴다.
    /// </summary>
    public static class CaveMapSetup
    {
        const string Menu = "Tools/Cave Escape/동굴 맵/";

        [MenuItem(Menu + "전부 만들기 (지형 + 장식 + 설치대)", false, 0)]
        static void All()
        {
            if (!CaveEditorUtil.CheckScene()) return;
            Rebuild();
        }

        [MenuItem(Menu + "1 지형 굽기", false, 20)]
        static void BakeTerrain() => CaveTerrainBaker.BakeTerrain();

        [MenuItem(Menu + "2 장식 배치", false, 21)]
        static void PlaceDecor() => CaveDecorPlacer.PlaceDecor();

        [MenuItem(Menu + "3 파이프 설치대 배치", false, 22)]
        static void PlacePads() => CaveDecorPlacer.PlacePads();

        [MenuItem(Menu + "4 서브씬 블록 굽기 (실험)", false, 23)]
        static void BakeSubsceneBlocks() => CaveTerrainBaker.BakeSubsceneBlocks();

        [MenuItem(Menu + "서브씬 블록 굽기 취소", false, 41)]
        static void RemoveSubsceneBlocks() => CaveTerrainBaker.RemoveSubsceneBlocks();

        [MenuItem(Menu + "방 마커 만들기", false, 80)]
        static void MakeMarkers() => CaveRoomLayoutTool.MakeMarkers();

        [MenuItem(Menu + "방 배치 저장", false, 81)]
        static void SaveRooms() => CaveRoomLayoutTool.Save();

        [MenuItem(Menu + "방 배치 저장하고 지형, 장식, 설치대 다시 만들기", false, 82)]
        static void SaveAndRebuild()
        {
            if (!CaveEditorUtil.CheckScene() || !CaveRoomLayoutTool.Save()) return;
            Rebuild();
            Debug.Log("지형, 장식, 설치대를 다시 만들었습니다. 이제 CaveSub를 열고 '4 서브씬 블록 굽기'를 한 뒤 저장하세요.");
        }

        [MenuItem(Menu + "방 배치를 기본값으로 되돌리기", false, 83)]
        static void ResetRooms() => CaveRoomLayoutTool.ResetRooms();

        [MenuItem(Menu + "배치한 장식과 설치대 지우기", false, 40)]
        static void RemovePlaced() => CaveDecorPlacer.RemovePlaced();

        [MenuItem(Menu + "지형 미리 보기 켜기", false, 60)]
        static void PreviewOn() => CaveTerrainPreview.Show();

        [MenuItem(Menu + "지형 미리 보기 끄기", false, 61)]
        static void PreviewOff() => CaveTerrainPreview.Hide();

        static void Rebuild()
        {
            CaveTerrainBaker.BakeTerrain();
            CaveDecorPlacer.PlaceDecor();
            CaveDecorPlacer.PlacePads();
        }
    }
}
