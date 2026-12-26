using System.Collections.Generic;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>플레이어가 고르는 설정. 게임 진행 저장과 따로 PlayerPrefs에 남긴다.</summary>
    public static class GameSettings
    {
        /// <summary>프레임 제한 값의 특수한 뜻.</summary>
        public const int MonitorRate = 0, Unlimited = -1;

        const string FrameLimitKey = "settings.frame_limit", VSyncKey = "settings.vsync";

        public static int FrameLimit
        {
            get => PlayerPrefs.GetInt(FrameLimitKey, MonitorRate);
            set => PlayerPrefs.SetInt(FrameLimitKey, value);
        }

        public static bool VSync
        {
            get => PlayerPrefs.GetInt(VSyncKey, 0) != 0;
            set => PlayerPrefs.SetInt(VSyncKey, value ? 1 : 0);
        }

        // 해상도와 화면 모드. 고른 값은 Unity가 스스로 기억한다.

        public static readonly FullScreenMode[] WindowModes =
            { FullScreenMode.Windowed, FullScreenMode.FullScreenWindow, FullScreenMode.ExclusiveFullScreen };

        public static void SetWindowMode(FullScreenMode mode) => Screen.fullScreenMode = mode;

        /// <summary>모니터가 지원하는 해상도를 작은 것부터. 주사율만 다른 항목은 하나로 합친다.</summary>
        public static List<Vector2Int> Resolutions(int minHeight)
        {
            var sizes = new List<Vector2Int>();
            foreach (Resolution resolution in Screen.resolutions)
            {
                var size = new Vector2Int(resolution.width, resolution.height);
                if (size.y >= minHeight && !sizes.Contains(size)) sizes.Add(size);
            }
            sizes.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));
            return sizes;
        }

        public static void SetResolution(Vector2Int size) => Screen.SetResolution(size.x, size.y, Screen.fullScreenMode);

        /// <summary>idleLimit가 0보다 크면 설정 대신 그 값으로 제한한다.</summary>
        public static void ApplyFrameRate(int idleLimit)
        {
            bool idle = idleLimit > 0;
            QualitySettings.vSyncCount = !idle && VSync ? 1 : 0;

            int limit = FrameLimit == MonitorRate ? Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value) : FrameLimit;
            Application.targetFrameRate = idle ? idleLimit : limit;
        }
    }
}
