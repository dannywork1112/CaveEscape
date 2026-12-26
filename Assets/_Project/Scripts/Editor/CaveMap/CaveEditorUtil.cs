using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CaveEscape
{
    /// <summary>동굴 맵 에디터 도구가 함께 쓰는 검사와 정리.</summary>
    public static class CaveEditorUtil
    {
        public const string ResourcesFolder = "Assets/_Project/Resources";

        /// <summary>실행 중이면 알리고 false를 돌려준다.</summary>
        public static bool NotPlaying()
        {
            if (!EditorApplication.isPlaying) return true;
            Debug.LogError("실행을 멈춘 뒤에 해 주세요.");
            return false;
        }

        public static bool CheckScene()
        {
            if (!NotPlaying()) return false;

            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || scene.name.EndsWith("Sub"))
            {
                Debug.LogError("동굴 씬(Cave)을 열어 둔 상태에서 해 주세요. 서브씬(CaveSub)이 아니라 메인 씬이어야 합니다.");
                return false;
            }

            return true;
        }

        public static void Remove(string objectName)
        {
            GameObject g;
            while ((g = GameObject.Find(objectName)) != null) Undo.DestroyObjectImmediate(g);
        }

        public static void EnsureFolder(string parent, string name)
        {
            if (!AssetDatabase.IsValidFolder(parent + "/" + name)) AssetDatabase.CreateFolder(parent, name);
        }
    }
}
