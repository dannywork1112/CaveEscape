using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CaveEscape
{
    /// <summary>장식과 파이프 설치대를 열린 씬에 배치하고 지운다.</summary>
    public static class CaveDecorPlacer
    {
        const string DecorRoot = "CaveDecorRoot";
        const string PadRoot = "CavePadRoot";

        public static void PlaceDecor()
        {
            if (!CaveEditorUtil.CheckScene()) return;
            CaveLayout.Reload();
            CaveEditorUtil.Remove(DecorRoot);
            CaveAssetStore.EnsureDataFolder();

            var root = new GameObject(DecorRoot);
            Undo.RegisterCreatedObjectUndo(root, "동굴 장식 배치");

            var temp = new GameObject("CaveDecorBake") { hideFlags = HideFlags.HideAndDontSave };
            try
            {
                var decor = temp.AddComponent<CaveDecor>();
                decor.PersistMesh = CaveAssetStore.Persist;
                decor.PersistMaterial = CaveAssetStore.Persist;
                decor.Bake(root.transform);
            }
            finally
            {
                Object.DestroyImmediate(temp);
            }

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            AssetDatabase.SaveAssets();
            Debug.Log("동굴 장식을 씬에 배치했습니다. 씬을 저장해 주세요.");
        }

        public static void PlacePads()
        {
            if (!CaveEditorUtil.CheckScene()) return;
            CaveLayout.Reload();
            CaveEditorUtil.Remove(PadRoot);
            CaveAssetStore.EnsureDataFolder();

            var root = new GameObject(PadRoot);
            Undo.RegisterCreatedObjectUndo(root, "파이프 설치대 배치");

            CaveDevices.Bake(root.transform, CaveAssetStore.Persist);

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            AssetDatabase.SaveAssets();
            Debug.Log("파이프 설치대를 씬에 배치했습니다. 씬을 저장해 주세요.");
        }

        public static void RemovePlaced()
        {
            CaveEditorUtil.Remove(DecorRoot);
            CaveEditorUtil.Remove(PadRoot);
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("배치한 장식과 설치대를 지웠습니다. 실행하면 예전처럼 코드로 만듭니다.");
        }
    }
}
