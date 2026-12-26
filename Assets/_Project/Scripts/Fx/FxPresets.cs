using UnityEngine;

namespace CaveEscape
{
    /// <summary>상황별 화면 연출 수치. 느낌을 바꾸려면 여기만 고친다.</summary>
    public static class FxPresets
    {
        public static ScreenImpulse BigBurst => GameData.ScreenFx.BigBurst;

        public static ScreenImpulse RageStart => GameData.ScreenFx.RageStart;

        public static ScreenImpulse RageCancel => GameData.ScreenFx.RageCancel;

        public static ScreenImpulse RageEnd => GameData.ScreenFx.RageEnd;

        public static ScreenImpulse ChargeStrong => GameData.ScreenFx.ChargeStrong;

        public static ScreenImpulse ChargeSuper => GameData.ScreenFx.ChargeSuper;

        public static ScreenImpulse ReleaseStrong => GameData.ScreenFx.ReleaseStrong;
    }
}
