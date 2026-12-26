using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 손에 든 무기 프리팹에 붙는다. 동작은 Animator의 클립이 맡고, 클립의 이벤트가 타격 시점을 알려 준다.
    /// 클립을 바꿔 끼워도 상태 이름(Idle, 공격 상태, Release, Charge)과 이벤트만 맞으면 코드는 그대로다.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public sealed class WeaponView : MonoBehaviour
    {
        const string IdleState = "Idle", ChargeState = "Charge", ReleaseState = "Release";
        const string SpeedParameter = "Speed", ChargeParameter = "Charge";
        const int ShakeLayer = 1;

        [Tooltip("평타 상태 이름. 여러 개면 번갈아 재생한다 (양손 주먹)")]
        public string[] AttackStates = { "Swing" };
        [Tooltip("타격 간격 중 동작에 쓰는 비율")]
        public float SwingRatio = 0.5f;
        [Tooltip("동작 시간 (최소, 최대)")]
        public Vector2 SwingTime = new Vector2(0.1f, 0.3f);
        [Tooltip("이 충전 비율부터 떨린다")]
        public float ShakeStart = 0.6f;
        [Tooltip("버프 중에 빛나는 부분")]
        public Renderer[] GlowRenderers = new Renderer[0];
        [Tooltip("빛과 도는 조각의 중심")]
        public Transform GlowCenter;

        Animator _animator;
        int _nextAttack;
        bool _charging;

        /// <summary>클립의 이벤트: (종류, 번호).</summary>
        public event Action<string, int> AttackEvent;

        Animator Animator
        {
            get
            {
                if (_animator == null)
                {
                    _animator = GetComponent<Animator>();
                    _animator.updateMode = AnimatorUpdateMode.UnscaledTime; // 타격 멈춤 중에도 손은 움직인다
                }
                return _animator;
            }
        }

        /// <summary>
        /// 애니메이션 이벤트가 부른다. stringParameter는 "Basic" 또는 "Special",
        /// intParameter는 몇 번째 특수 기술인지(0부터).
        /// </summary>
        public void OnAttackEvent(AnimationEvent e) => AttackEvent?.Invoke(e.stringParameter, e.intParameter);

        /// <summary>interval 간격의 타격 동작을 재생한다. released면 모았다가 내리치는 동작.</summary>
        public void PlayAttack(float interval, bool released)
        {
            float duration = Mathf.Min(Mathf.Clamp(interval * SwingRatio, SwingTime.x, SwingTime.y), interval);
            string state = released && Has(ReleaseState) ? ReleaseState : AttackStates[_nextAttack++ % AttackStates.Length];
            Play(state, 1f / Mathf.Max(0.01f, duration)); // 클립 길이는 1초
        }

        /// <summary>특수 기술 동작(Special0, Special1, ...)이 있으면 재생한다. 없으면 false.</summary>
        public bool PlayCast(int index)
        {
            string state = "Special" + index;
            if (!Has(state)) return false;
            Play(state, 1f);
            return true;
        }

        /// <summary>충전 정도(0~1)에 맞는 자세. null이면 충전을 끝낸다.</summary>
        public void SetCharge(float? progress)
        {
            if (!progress.HasValue)
            {
                if (!_charging) return;
                _charging = false;
                SetShake(0f);
                Animator.Play(IdleState, 0);
                return;
            }

            if (!Has(ChargeState)) return;
            if (!_charging)
            {
                _charging = true;
                Animator.Play(ChargeState, 0);
            }
            Animator.SetFloat(ChargeParameter, Mathf.Min(progress.Value, 0.999f));
            SetShake(Mathf.Clamp01((progress.Value - ShakeStart) / Mathf.Max(0.01f, 1f - ShakeStart)));
        }

        void Play(string state, float speed)
        {
            _charging = false;
            SetShake(0f);
            Animator.SetFloat(SpeedParameter, speed);
            Animator.Play(state, 0, 0f);
        }

        void SetShake(float weight)
        {
            if (Animator.layerCount > ShakeLayer) Animator.SetLayerWeight(ShakeLayer, weight);
        }

        bool Has(string state) => Animator.HasState(0, Animator.StringToHash(state));

        void OnDisable() => _charging = false;
    }
}
