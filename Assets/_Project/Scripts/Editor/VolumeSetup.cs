using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace CaveEscape
{
    /// <summary>
    /// 메뉴 Tools > Cave Escape > 후처리 볼륨 배치. 열려 있는 씬에 동굴 분위기 볼륨(CaveVolume)과 타격 효과 볼륨(Fx Volume)을 만든다.
    /// 프로파일은 Assets/_Project/Data/Volumes 아래 에셋으로 저장되어 인스펙터에서 값을 바꿀 수 있다.
    /// 씬에 이미 같은 이름의 볼륨이 있으면 코드는 새로 만들지 않고 그것을 쓴다.
    /// </summary>
    public static class VolumeSetup
    {
        const string Root = "Assets/_Project/Data";
        const string Folder = Root + "/Volumes";

        [MenuItem("Tools/Cave Escape/후처리 볼륨 배치")]
        static void Create()
        {
            EnsureFolder();

            VolumeProfile cave = BuildProfile("CaveVolumeProfile", p =>
            {
                Bloom bloom = Add<Bloom>(p);
                bloom.threshold.Override(0.85f);
                bloom.intensity.Override(1.1f);
                bloom.scatter.Override(0.72f);
                bloom.tint.Override(new Color(0.9f, 0.95f, 1f));

                Vignette vignette = Add<Vignette>(p);
                vignette.intensity.Override(0.34f);
                vignette.smoothness.Override(0.55f);

                ColorAdjustments color = Add<ColorAdjustments>(p);
                color.postExposure.Override(0.35f);
                color.contrast.Override(10f);
                color.saturation.Override(14f);

                Tonemapping tone = Add<Tonemapping>(p);
                tone.mode.Override(TonemappingMode.ACES);
            });

            VolumeProfile fx = BuildProfile("FxVolumeProfile", p =>
            {
                LensDistortion lens = Add<LensDistortion>(p);
                lens.intensity.Override(0f);
                ChromaticAberration chroma = Add<ChromaticAberration>(p);
                chroma.intensity.Override(0f);
            });

            Place("CaveVolume", cave, 20f, 1f);
            Place("Fx Volume", fx, 50f, 0f); // 타격 효과 볼륨은 코드가 필요할 때만 weight를 올린다
            EditorSceneManager.MarkAllScenesDirty();
            AssetDatabase.SaveAssets();
            Debug.Log("후처리 볼륨을 배치했습니다. 씬을 저장해 주세요.");
        }

        static void EnsureFolder()
        {
            if (!AssetDatabase.IsValidFolder(Root)) AssetDatabase.CreateFolder("Assets/_Project", "Data");
            if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder(Root, "Volumes");
        }

        static T Add<T>(VolumeProfile profile) where T : VolumeComponent
        {
            T component = profile.Add<T>(false);
            AssetDatabase.AddObjectToAsset(component, profile);
            return component;
        }

        static VolumeProfile BuildProfile(string assetName, System.Action<VolumeProfile> fill)
        {
            string path = Folder + "/" + assetName + ".asset";
            // 이미 있으면 지우고 다시 만든다 (이 메뉴는 기본값으로 되돌리는 용도)
            if (AssetDatabase.LoadAssetAtPath<VolumeProfile>(path) != null) AssetDatabase.DeleteAsset(path);
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);
            fill(profile);
            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
            return profile;
        }

        static void Place(string objectName, VolumeProfile profile, float priority, float weight)
        {
            GameObject go = GameObject.Find(objectName);
            if (go == null)
            {
                go = new GameObject(objectName);
                Undo.RegisterCreatedObjectUndo(go, "후처리 볼륨 배치");
            }

            var volume = go.GetComponent<Volume>();
            if (volume == null) volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = priority;
            volume.weight = weight;
            volume.sharedProfile = profile;
            EditorUtility.SetDirty(volume);
        }
    }
}
