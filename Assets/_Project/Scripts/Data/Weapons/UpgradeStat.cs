using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>능력치 하나. 레벨이 오르면 여러 옵션이 함께 오른다.</summary>
    [Serializable]
    public class UpgradeStat
    {
        [Tooltip("문구 키 (StringTable)")]
        public string NameKey;
        public string Name => StringTable.Get(NameKey);
        [Range(1, 30)] public int MaxLevel = 10;
        [Tooltip("0레벨에서 1레벨로 올리는 비용 (원)")]
        public int BaseCost = 300;
        [Tooltip("레벨마다 비용에 곱하는 배율")]
        [Range(1f, 3f)] public float CostGrowth = 1.45f;
        public UpgradeEffect[] Effects = new UpgradeEffect[0];

        public int Cost(int level) => Mathf.RoundToInt(BaseCost * Mathf.Pow(CostGrowth, level));

        public float Multiplier(UpgradeEffect effect, int level)
        {
            float t = MaxLevel > 0 ? Mathf.Clamp01(level / (float)MaxLevel) : 0f;
            return 1f + (effect.AtMax - 1f) * Mathf.Clamp01(effect.Curve.Evaluate(t));
        }

        /// <summary>화면에 보이는 옵션 이름. MenuRules의 EffectNames에서 찾는다.</summary>
        public static string Label(UpgradeTarget target)
        {
            foreach (EffectName name in GameData.Menu.EffectNames)
                if (name.Target == target) return name.Label;
            return target.ToString();
        }
    }
}
