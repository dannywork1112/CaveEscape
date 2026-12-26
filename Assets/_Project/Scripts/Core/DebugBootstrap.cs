using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 디버그 빌드와 에디터에서만 성능 도구(<see cref="PerfOverlay"/>, <see cref="PerfCapture"/>)를 씬에 자동으로 붙인다.
    /// 배포 빌드(Development Build를 끈 빌드)에서는 아무것도 만들지 않는다. 씬에 직접 넣을 필요가 없다.
    /// </summary>
    public static class DebugBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Create()
        {
            if (!Debug.isDebugBuild) return;
            if (Object.FindFirstObjectByType<PerfOverlay>() != null) return;

            var go = new GameObject("PerfTools");
            Object.DontDestroyOnLoad(go);
            go.AddComponent<PerfOverlay>();
            go.AddComponent<PerfCapture>();
            go.AddComponent<DebugPicker>();
        }
    }
}
