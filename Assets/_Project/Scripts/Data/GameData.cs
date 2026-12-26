using UnityEngine;

namespace CaveEscape
{
    /// <summary>Resources/Balance의 데이터 에셋을 읽는다. 밸런스 수치는 코드가 아니라 이 에셋들에 있다.</summary>
    public static class GameData
    {
        static WeaponUpgradeTable _weapons;
        static VacuumUpgradeTable _vacuum;
        static CaveConfig _cave;
        static CaveAtmosphere _atmosphere;
        static PlayerTuning _player;
        static SkillTuning _skill;
        static ToolTuning _tool;
        static TerrainRules _terrain;
        static VacuumRules _vacuumRules;
        static SellRules _sell;
        static ChainBuffLook _chainLook;
        static CaveTerrainRules _caveTerrain;
        static StringTable _strings;
        static CaveMarkerLook _markerLook;
        static CaveDecorRules _decor;
        static CavePipeRules _pipes;
        static ToolLook _toolLook;
        static WorldVisualRules _visuals;
        static UiTheme _theme;
        static HudRules _hud;
        static MessageText _messages;
        static UiLayout _layout;
        static SkillHudRules _skillHud;
        static MenuRules _menu;
        static SoundRules _soundRules;
        static ScreenFxRules _screenFxRules;
        static ImpactFxRules _impactRules;
        static SkillFxRules _skillFxRules;
        static ParticleRules _particlesRules;
        static VacuumFxRules _vacuumFxRules;

        public static WeaponUpgradeTable Weapons => Get(ref _weapons, "Balance/WeaponUpgradeTable");
        public static VacuumUpgradeTable Vacuum => Get(ref _vacuum, "Balance/VacuumUpgradeTable");
        public static CaveConfig Cave => Get(ref _cave, "Balance/CaveConfig");
        public static CaveAtmosphere Atmosphere => Get(ref _atmosphere, "Balance/CaveAtmosphere");
        public static PlayerTuning Player => Get(ref _player, "Balance/PlayerTuning");
        public static SkillTuning Skill => Get(ref _skill, "Balance/SkillTuning");
        public static ToolTuning Tool => Get(ref _tool, "Balance/ToolTuning");
        public static TerrainRules TerrainRules => Get(ref _terrain, "Balance/TerrainRules");
        public static VacuumRules VacuumRules => Get(ref _vacuumRules, "Balance/VacuumRules");
        public static SellRules SellRules => Get(ref _sell, "Balance/SellRules");
        public static ChainBuffLook ChainLook => Get(ref _chainLook, "Balance/ChainBuffLook");
        public static CaveTerrainRules CaveTerrain => Get(ref _caveTerrain, "Balance/CaveTerrainRules");
        public static StringTable Strings => Get(ref _strings, "Balance/StringTable");
        public static CaveMarkerLook MarkerLook => Get(ref _markerLook, "Balance/CaveMarkerLook");
        public static CaveDecorRules Decor => Get(ref _decor, "Balance/CaveDecorRules");
        public static CavePipeRules Pipes => Get(ref _pipes, "Balance/CavePipeRules");
        public static ToolLook ToolLook => Get(ref _toolLook, "Balance/ToolLook");
        public static WorldVisualRules Visuals => Get(ref _visuals, "Balance/WorldVisualRules");
        public static UiTheme Theme => Get(ref _theme, "Balance/UiTheme");
        public static UiLayout Layout => Get(ref _layout, "Balance/UiLayout");
        public static HudRules Hud => Get(ref _hud, "Balance/HudRules");
        public static SkillHudRules SkillHud => Get(ref _skillHud, "Balance/SkillHudRules");
        public static MessageText Messages => Get(ref _messages, "Balance/MessageText");
        public static MenuRules Menu => Get(ref _menu, "Balance/MenuRules");
        public static SoundRules Sound => Get(ref _soundRules, "Balance/SoundRules");
        public static ScreenFxRules ScreenFx => Get(ref _screenFxRules, "Balance/ScreenFxRules");
        public static ImpactFxRules Impact => Get(ref _impactRules, "Balance/ImpactFxRules");
        public static SkillFxRules SkillFx => Get(ref _skillFxRules, "Balance/SkillFxRules");
        public static ParticleRules Particles => Get(ref _particlesRules, "Balance/ParticleRules");
        public static VacuumFxRules VacuumFx => Get(ref _vacuumFxRules, "Balance/VacuumFxRules");

        static T Get<T>(ref T cache, string path) where T : ScriptableObject
        {
            if (cache != null) return cache;
            cache = Resources.Load<T>(path);
#if UNITY_EDITOR
            // 서브씬을 굽는 별도 작업 프로세스에서는 Resources를 못 읽을 수 있어 에셋을 직접 읽는다.
            if (cache == null) cache = UnityEditor.AssetDatabase.LoadAssetAtPath<T>($"Assets/_Project/Resources/{path}.asset");
#endif
            if (cache == null) Debug.LogError($"데이터 에셋이 없습니다: Resources/{path}");
            return cache;
        }
    }
}
