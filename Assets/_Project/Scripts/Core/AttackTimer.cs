using UnityEngine;

namespace CaveEscape
{
    /// <summary>타격 간격, 행동 잠금, 타격 순간의 시간 멈춤을 관리한다. 시간은 모두 unscaledTime 기준.</summary>
    public sealed class AttackTimer
    {
        float _lockEnd, _hitStopEnd;

        /// <summary>다음 타격을 보낼 수 있는 때.</summary>
        public float NextHit { get; private set; }
        /// <summary>다음 타격이 처리될 때 멈출 시간 (초).</summary>
        public float PendingStop { get; set; }
        /// <summary>마지막 타격의 간격이 아직 끝나지 않았다.</summary>
        public bool Swinging => Time.unscaledTime < _lockEnd;
        public bool Ready => Time.unscaledTime >= NextHit;

        public void Delay(float seconds) => NextHit = Time.unscaledTime + seconds;

        /// <summary>타격 하나를 시작한다. 간격 동안 무기와 메뉴를 바꿀 수 없다.</summary>
        public void Swing(float interval)
        {
            NextHit = Time.unscaledTime + interval;
            _lockEnd = NextHit;
        }

        public void StopFor(float seconds)
        {
            if (seconds > 0.001f) _hitStopEnd = Time.unscaledTime + seconds;
        }

        /// <summary>맞는 순간 아주 잠깐 시간을 늦춘다 (타격감).</summary>
        public void UpdateHitStop()
        {
            if (_hitStopEnd <= 0f) return;
            if (Time.unscaledTime < _hitStopEnd) Time.timeScale = GameData.Skill.HitStopTimeScale;
            else
            {
                Time.timeScale = 1f;
                _hitStopEnd = 0f;
            }
        }
    }
}
