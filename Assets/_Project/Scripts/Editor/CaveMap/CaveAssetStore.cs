using UnityEditor;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>장식과 설치대를 구울 때 만든 메시·재질을 에셋으로 저장한다.</summary>
    public static class CaveAssetStore
    {
        const string Parent = "Assets/_Project/Data";
        const string Name = "CaveDecor";
        const string DataFolder = Parent + "/" + Name;

        public static void EnsureDataFolder() => CaveEditorUtil.EnsureFolder(Parent, Name);

        // 같은 이름의 에셋이 있으면 그 에셋에 값만 덮어써서 씬이 가리키는 참조가 바뀌지 않게 한다.
        public static Mesh Persist(Mesh mesh)
        {
            string path = DataFolder + "/" + mesh.name + ".asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null)
            {
                EditorUtility.CopySerialized(mesh, existing);
                Object.DestroyImmediate(mesh);
                return existing;
            }

            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        public static Material Persist(Material material)
        {
            string path = DataFolder + "/" + material.name + ".mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null)
            {
                EditorUtility.CopySerialized(material, existing);
                Object.DestroyImmediate(material);
                return existing;
            }

            AssetDatabase.CreateAsset(material, path);
            return material;
        }
    }
}
