using UnityEngine;

namespace CaveEscape
{
    /// <summary>무기 평타, 특수 공격, 업그레이드를 합쳐 이번 타격의 값을 만든다.</summary>
    public sealed class StrikeComposer
    {
        readonly WeaponInventory _inventory;
        readonly WeaponArsenal _arsenal;
        readonly SkillSet _skills;
        readonly StrikeProfile _fallback;

        public StrikeComposer(WeaponInventory inventory, WeaponArsenal arsenal, SkillSet skills)
        {
            _inventory = inventory;
            _arsenal = arsenal;
            _skills = skills;
            _fallback = ScriptableObject.CreateInstance<StrikeProfile>(); // 무기에 평타 에셋이 없을 때의 기본값
        }

        /// <summary>타격 강도. 무기 업그레이드에 따른 값에 특수 공격의 영향을 더한다.</summary>
        public float Strength => _arsenal.Strength(_inventory.Current) * _skills.Power;

        /// <summary>무기 평타의 값.</summary>
        public StrikeValues Base()
        {
            WeaponProfile weapon = _inventory.Current;
            return (weapon != null && weapon.Basic != null ? weapon.Basic : _fallback).ToValues();
        }

        public float Range => Base().Range + _arsenal.Bonus(_inventory.Current).Range;

        public StrikeValues Compose()
        {
            StrikeProfile special = _skills.SelectStrike();
            StrikeValues v = special != null ? special.ToValues() : Base();

            // 특수 기술의 배율만큼 범위와 위력이 커진다
            float scale = _skills.Scale;
            v.Radius *= scale;
            v.Depth *= scale;
            v.Push *= scale;
            v.Spread *= scale;
            v.Lift *= scale;

            // 범위와 깊이는 블록 개수로 센다. 업그레이드는 칸 수와 층 수를 더한다.
            // 특수 기술로 크기가 바뀐 비율만큼 개수도 같이 바뀐다 (반올림, 최소 1).
            WeaponBonus bonus = _arsenal.Bonus(_inventory.Current);
            if (v.Blocks > 0)
            {
                StrikeValues basic = Base();
                float wide = v.Radius / Mathf.Max(0.01f, basic.Radius);
                float deep = v.Depth / Mathf.Max(0.01f, basic.Depth);
                v.Blocks = Mathf.Max(1, Mathf.FloorToInt((v.Blocks + bonus.Blocks) * wide + 0.5f));
                v.Layers = Mathf.Max(1, Mathf.FloorToInt((Mathf.Max(1, v.Layers) + bonus.Layers) * deep + 0.5f));
                _skills.ModifyStrike(ref v);
            }

            v.Range += bonus.Range;
            float power = _arsenal.PushMultiplier(_inventory.Current);
            v.Push *= power;
            v.Spread *= power;
            v.Lift *= power;
            v.Interval = Mathf.Max(GameData.Weapons.MinAttackInterval, v.Interval / (1f + bonus.SpeedBoost));
            return v;
        }
    }
}
