using System.IO;
using Unity.Collections;
using Unity.Mathematics;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>동굴 지형 파일 굽기와 서브씬 블록 굽기 설정.</summary>
    public static class CaveTerrainBaker
    {
        public static void BakeTerrain()
        {
            CaveLayout.Reload();
            float cell = CaveLayout.Cell;
            int3 dim = CaveLayout.DimFor(cell);
            var grid = new NativeArray<byte>(dim.x * dim.y * dim.z, Allocator.Persistent);
            try
            {
                CaveTool.Generate(grid, dim, cell);
                byte[] data = CaveMapBake.Encode(grid, dim, cell);
                CaveEditorUtil.EnsureFolder("Assets/_Project", "Resources");
                string path = CaveEditorUtil.ResourcesFolder + "/" + CaveMapBake.ResourceName + ".bytes";
                File.WriteAllBytes(Path.Combine(Directory.GetCurrentDirectory(), path), data);
                AssetDatabase.ImportAsset(path);
                Debug.Log($"동굴 지형을 저장했습니다: {path} ({dim.x}x{dim.y}x{dim.z}칸, {data.Length / 1024} KB)");
            }
            finally
            {
                grid.Dispose();
            }
        }

        public static void BakeSubsceneBlocks()
        {
            if (!CaveEditorUtil.NotPlaying()) return;

            var voxel = Object.FindFirstObjectByType<VoxelAuthoring>();
            if (voxel == null || voxel.BlockPrefab == null)
            {
                Debug.LogError("VoxelAuthoring이 있는 동굴 서브씬(CaveSub)을 열어 둔 상태에서 해 주세요. Cave 씬의 SubScene에서 Open을 켜면 됩니다.");
                return;
            }

            string mapPath = CaveEditorUtil.ResourcesFolder + "/" + CaveMapBake.ResourceName + ".bytes";
            if (AssetDatabase.LoadAssetAtPath<TextAsset>(mapPath) == null) BakeTerrain();

            var authoring = voxel.GetComponent<CaveBlocksAuthoring>();
            if (authoring == null) authoring = Undo.AddComponent<CaveBlocksAuthoring>(voxel.gameObject);
            authoring.BlockPrefab = voxel.BlockPrefab;
            authoring.Map = AssetDatabase.LoadAssetAtPath<TextAsset>(mapPath);
            EditorUtility.SetDirty(authoring);
            EditorSceneManager.MarkSceneDirty(voxel.gameObject.scene);
            Debug.Log("서브씬에 동굴 블록 굽기 설정을 넣었습니다. 서브씬을 저장하고 Open을 끄면 굽기가 시작됩니다. 블록이 많아 시간이 걸릴 수 있습니다.");
        }

        public static void RemoveSubsceneBlocks()
        {
            var authoring = Object.FindFirstObjectByType<CaveBlocksAuthoring>();
            if (authoring == null) return;

            EditorSceneManager.MarkSceneDirty(authoring.gameObject.scene);
            Undo.DestroyObjectImmediate(authoring);
            Debug.Log("서브씬 블록 굽기를 뺐습니다. 서브씬을 저장하면 실행할 때 예전처럼 블록을 만듭니다.");
        }
    }
}
