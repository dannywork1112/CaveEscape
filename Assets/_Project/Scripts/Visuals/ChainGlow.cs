using UnityEngine;

namespace CaveEscape
{
    /// <summary>버프 중인 도구의 발광: 날 색과 발광이 맥동하고, 빛과 도는 조각이 붙는다.</summary>
    public sealed class ChainGlow
    {
        static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

        readonly Material[] _materials;
        readonly Color[] _colors;
        readonly GameObject _root;
        readonly Light _light;
        readonly Transform[] _shards;
        bool _on;

        public ChainGlow(Transform parent, Vector3 center, RuntimeResources resources, params Transform[] parts)
        {
            _materials = new Material[parts.Length];
            _colors = new Color[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                _materials[i] = parts[i].GetComponent<Renderer>().sharedMaterial;
                _colors[i] = _materials[i].color;
            }

            ChainBuffLook look = GameData.ChainLook;
            _root = new GameObject("ChainGlow");
            _root.transform.SetParent(parent, false);
            _root.transform.localPosition = center;
            _light = _root.AddComponent<Light>();
            _light.type = LightType.Point;
            _light.color = look.Color;
            _light.range = look.LightRange;
            _light.shadows = LightShadows.None;

            _shards = new Transform[Mathf.Max(0, look.ShardCount)];
            for (int i = 0; i < _shards.Length; i++)
            {
                _shards[i] = PrimitiveParts.Box(_root.transform, Vector3.zero, Vector3.one * look.ShardSize, look.Color, resources);
                Material material = _shards[i].GetComponent<Renderer>().sharedMaterial;
                material.EnableKeyword("_EMISSION");
                material.SetColor(EmissionColor, look.Color * look.Emission);
            }

            _root.SetActive(false);
        }

        public void Update(bool on, float timeLeft)
        {
            if (!on)
            {
                if (_on) Restore();
                return;
            }

            ChainBuffLook look = GameData.ChainLook;
            float now = Time.unscaledTime;
            bool dim = timeLeft < look.WarnTime && Mathf.Sin(now * look.BlinkSpeed) > 0f; // 끝나기 직전에는 깜빡인다
            float pulse = dim ? 0.15f : 0.7f + 0.3f * Mathf.Sin(now * look.PulseSpeed);
            _on = true;
            _root.SetActive(true);
            _light.intensity = look.LightIntensity * pulse;

            for (int i = 0; i < _materials.Length; i++)
            {
                _materials[i].color = Color.Lerp(_colors[i], look.Color, pulse);
                _materials[i].EnableKeyword("_EMISSION");
                _materials[i].SetColor(EmissionColor, look.Color * (look.Emission * pulse));
            }

            for (int i = 0; i < _shards.Length; i++)
            {
                float angle = now * look.ShardSpeed + i * Mathf.PI * 2f / _shards.Length;
                _shards[i].localPosition = new Vector3(Mathf.Cos(angle) * look.ShardRadius, Mathf.Sin(angle) * look.ShardRadius, Mathf.Sin(angle * 2f) * look.ShardRadius);
                _shards[i].localRotation = Quaternion.Euler(angle * 90f, angle * 60f, 0f);
            }
        }

        void Restore()
        {
            _on = false;
            _root.SetActive(false);
            for (int i = 0; i < _materials.Length; i++)
            {
                _materials[i].color = _colors[i];
                _materials[i].SetColor(EmissionColor, Color.black);
            }
        }
    }
}
