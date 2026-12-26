using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace CaveEscape
{
    /// <summary>장식의 수정·바위 재질. 같은 색은 한 번만 만든다.</summary>
    public sealed class DecorMaterials
    {
        static CaveDecorRules Rules => GameData.Decor;

        readonly Dictionary<int, Material> _materials = new Dictionary<int, Material>();
        readonly RuntimeResources _resources;
        readonly Func<Material, Material> _persist; // 에디터에서 굽는 중이면 에셋으로 저장한다
        readonly Shader _lit;

        public DecorMaterials(RuntimeResources resources, Func<Material, Material> persist)
        {
            _resources = resources;
            _persist = persist;
            _lit = Shader.Find("Universal Render Pipeline/Lit");
            if (_lit == null) _lit = Shader.Find("Standard");
        }

        public Material Crystal(Color glow)
        {
            int key = 1000 + (int)(glow.r * 255f) * 65536 / 255 + (int)(glow.g * 255f) * 256 / 255 + (int)(glow.b * 255f);
            if (_materials.TryGetValue(key, out Material cached)) return cached;

            var m = new Material(_lit) { name = "CrystalGlow_" + key };
            Color dark = Color.Lerp(glow, Color.black, Rules.CrystalDarken);
            SetColor(m, dark);
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", glow * Rules.CrystalEmission);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", Rules.CrystalSmoothness);
            if (_persist != null) m = _persist(m);
            else _resources.Own(m);
            _materials[key] = m;
            return m;
        }

        public Material Rock(Color rock)
        {
            int key = 5000 + (int)(rock.r * 255f) * 65536 / 255 + (int)(rock.g * 255f) * 256 / 255 + (int)(rock.b * 255f);
            if (_materials.TryGetValue(key, out Material cached)) return cached;

            var m = new Material(_lit) { name = "DecoRock_" + key };
            SetColor(m, rock);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", Rules.RockSmoothness);
            if (_persist != null) m = _persist(m);
            else _resources.Own(m);
            _materials[key] = m;
            return m;
        }

        static void SetColor(Material m, Color c)
        {
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        }
    }
}
