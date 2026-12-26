using UnityEngine;

namespace CaveEscape
{
    /// <summary>설치대의 재질 세 가지(꺼짐, 켜짐, 바닥 창살).</summary>
    public sealed class PipeMaterials
    {
        static CavePipeRules Rules => GameData.Pipes;

        public Material Off { get; }
        public Material On { get; }
        public Material Grate { get; }

        /// <summary>persist가 있으면(에디터에서 굽는 중) 에셋으로 저장하고, 없으면 resources가 나중에 지운다.</summary>
        public PipeMaterials(RuntimeResources resources, System.Func<Material, Material> persist)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Off = Make(shader, Rules.Off, "PipePad_Off", persist);
            On = Make(shader, Rules.On, "PipePad_On", persist);
            Grate = Make(shader, Rules.Grate, "PipePad_Grate", persist);
            if (persist != null) return; // 에셋으로 저장한 재질은 지우지 않는다
            resources.Own(Off);
            resources.Own(On);
            resources.Own(Grate);
        }

        static Material Make(Shader shader, in SurfaceLook look, string materialName, System.Func<Material, Material> persist)
        {
            Color emission = look.Emission * look.EmissionPower;
            var m = new Material(shader) { name = materialName };
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", look.Color);
            if (m.HasProperty("_Color")) m.SetColor("_Color", look.Color);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", look.Smoothness);
            if (emission.maxColorComponent > 0f)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", emission);
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            }

            return persist != null ? persist(m) : m;
        }
    }
}
