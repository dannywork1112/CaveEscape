using System;
using System.Collections.Generic;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>무기마다 <see cref="WeaponView"/> 프리팹을 하나씩 만들어 카메라에 붙이고, 든 것만 보인다.</summary>
    public sealed class WeaponViews
    {
        sealed class Held
        {
            public WeaponView View;
            public ChainGlow Glow;
        }

        readonly Dictionary<WeaponProfile, Held> _held = new();
        readonly WeaponInventory _inventory;

        /// <summary>든 무기의 애니메이션 이벤트: (종류, 번호).</summary>
        public event Action<string, int> AttackEvent;

        public WeaponViews(Transform camera, WeaponInventory inventory, RuntimeResources resources)
        {
            _inventory = inventory;
            for (int i = 0; i < inventory.Count; i++)
            {
                WeaponProfile weapon = inventory.Get(i);
                if (weapon == null || _held.ContainsKey(weapon)) continue;
                if (weapon.ViewPrefab == null)
                {
                    Debug.LogError($"무기 프리팹이 없습니다: {weapon.name}. Tools > Cave Escape > 무기·청소기 프리팹 만들기를 실행해 주세요.");
                    continue;
                }

                var held = new Held { View = UnityEngine.Object.Instantiate(weapon.ViewPrefab, camera, false) };
                held.View.AttackEvent += (kind, index) => AttackEvent?.Invoke(kind, index);
                held.Glow = CreateGlow(held.View, resources);
                held.View.gameObject.SetActive(false);
                _held.Add(weapon, held);
            }
        }

        static ChainGlow CreateGlow(WeaponView view, RuntimeResources resources)
        {
            if (view.GlowRenderers.Length == 0 || view.GlowCenter == null) return null;
            var parts = new Transform[view.GlowRenderers.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                // 발광은 재질 색을 바꾸므로, 에셋이 바뀌지 않게 사본을 쓴다
                resources.Own(view.GlowRenderers[i].material);
                parts[i] = view.GlowRenderers[i].transform;
            }
            return new ChainGlow(view.GlowCenter, Vector3.zero, resources, parts);
        }

        Held Current
        {
            get
            {
                WeaponProfile weapon = _inventory.Current != null ? _inventory.Current : _inventory.Get(0);
                return weapon != null && _held.TryGetValue(weapon, out Held held) ? held : null;
            }
        }

        void Show(Held shown)
        {
            foreach (Held held in _held.Values)
                if (held.View.gameObject.activeSelf != (held == shown)) held.View.gameObject.SetActive(held == shown);
        }

        /// <summary>든 무기의 타격 동작. 보여 줄 프리팹이 없으면 false.</summary>
        public bool PlayAttack(float interval, bool released)
        {
            Held held = Current;
            if (held == null) return false;
            Show(held);
            held.View.PlayAttack(interval, released);
            return true;
        }

        /// <summary>든 무기의 index번째 특수 기술 동작. 동작이 없으면 false.</summary>
        public bool PlayCast(int index)
        {
            Held held = Current;
            if (held == null) return false;
            Show(held);
            return held.View.PlayCast(index);
        }

        /// <summary>hidden이면(청소기) 모두 숨긴다. 충전 자세와 버프 발광을 갱신한다.</summary>
        public void Update(bool hidden, SkillSet skills)
        {
            Held held = hidden ? null : Current;
            Show(held);
            if (held == null) return;

            WeaponSkill skill = skills.Selected;
            held.View.SetCharge(skill?.HoldProgress);
            float? glow = skill?.GlowTime;
            held.Glow?.Update(glow.HasValue, glow ?? 0f);
        }
    }
}
