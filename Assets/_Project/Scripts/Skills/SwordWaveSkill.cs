using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 검기: 우클릭하면 일정 시간 동안 벨 때마다 검기가 나간다. 날아가는 검기는 <see cref="SwordWaveFlight"/>가 맡는다.
    /// 지속시간이 끝나면 검을 들고 있을 때 큰 검기가 한 번 나간다. 쿨타임은 효과가 끝난 뒤부터 돈다.
    /// </summary>
    public sealed class SwordWaveSkill : WeaponSkill
    {
        readonly SwordWaveData _data;
        readonly SwordWaveFlight _flight;
        float _duration, _activeUntil, _readyAt;
        bool _finisherPending, _wasActive;

        public SwordWaveSkill(SkillContext context, WeaponProfile weapon, SwordWaveData data) : base(context, weapon)
        {
            _data = data;
            _flight = new SwordWaveFlight(context.Terrain);
        }

        public bool Active => Time.unscaledTime < _activeUntil;
        public float TimeLeft => Mathf.Max(0f, _activeUntil - Time.unscaledTime);
        /// <summary>남은 지속시간의 비율 (1에서 0으로).</summary>
        public float Remaining => _duration > 0f ? Mathf.Clamp01(TimeLeft / _duration) : 0f;
        public string GaugeText => _data.GaugeText;

        public override float? GlowTime => Active ? TimeLeft : null;
        public override SkillGauge CreateGauge() => new SwordWaveGauge(this);
        public override void OnSecondary() => Activate();

        int Total => _data.Count + Bonus.WaveCount;
        float TotalDuration => _data.Duration + Bonus.WaveTime;

        void Activate()
        {
            float now = Time.unscaledTime;
            if (now < _readyAt || _finisherPending) return;

            _duration = TotalDuration;
            _activeUntil = now + _duration;
            _readyAt = _activeUntil + _data.Cooldown;
            _finisherPending = _wasActive = true;
            Context.Fx.ChainStart();
        }

        /// <summary>검을 휘두를 때 부른다. 발동 중이면 부채꼴로 검기를 내보낸다.</summary>
        public override void OnSwing(in SwingInfo swing)
        {
            if (!Active) return;

            int count = Total;
            for (int i = 0; i < count; i++)
            {
                float angle = (i - (count - 1) * 0.5f) * _data.SpreadAngle;
                Launch(_data.Wave, swing.Ray, angle, NextTilt(), swing.Strength, new HashSet<int3>(), _data.Wave.MaxCells);
            }
        }

        /// <summary>날아가는 검기를 움직인다. 이번 프레임에 마무리 검기가 나갔으면 true.</summary>
        public override bool AfterStrike(Ray ray, float strength, bool canFire, bool held)
        {
            if (_wasActive && !Active)
            {
                _wasActive = false;
                Context.Fx.ChainEnd();
            }

            bool finished = false;
            if (_finisherPending && !Active && canFire && held)
            {
                _finisherPending = false;
                LaunchFinisher(ray, strength);
                Context.Fx.ChargeRelease(2);
                finished = true;
            }

            _flight.Advance(Time.deltaTime);
            return finished;
        }

        // 모양의 획을 한꺼번에 낸다. 칸 수 한도는 획끼리 나눠서 조각이 획 수만큼 늘지 않게 한다.
        void LaunchFinisher(Ray ray, float strength)
        {
            float[] angles = NextPattern();
            var touched = new HashSet<int3>();
            int cells = _data.Finisher.MaxCells / angles.Length;
            foreach (float angle in angles)
                Launch(_data.Finisher, ray, 0f, angle, strength, touched, cells);
        }

        float[] NextPattern()
        {
            SlashPattern[] patterns = _data.FinisherPatterns;
            float[] angles = patterns == null || patterns.Length == 0 ? null : patterns[UnityEngine.Random.Range(0, patterns.Length)].Angles;
            return angles == null || angles.Length == 0 ? new[] { 0f } : angles;
        }

        void Launch(in WaveShape shape, Ray ray, float yaw, float roll, float strength, HashSet<int3> touched, int maxCells)
        {
            // 기울기는 판정에도 함께 적용되어 보이는 대로 베인다.
            Quaternion rotation = Quaternion.LookRotation(ray.direction)
                                  * Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(0f, 0f, roll);
            _flight.Launch(_data, shape, ray.origin, rotation, strength, touched, maxCells);
        }

        float NextTilt()
        {
            float[] tilts = _data.Tilts;
            if (tilts == null || tilts.Length == 0) return 0f;
            return tilts[UnityEngine.Random.Range(0, tilts.Length)];
        }

        public override void ClearEffects()
        {
            _flight.Clear();
            _activeUntil = _readyAt = 0f;
            _finisherPending = _wasActive = false;
        }

        public override string Status()
        {
            float now = Time.unscaledTime;
            if (now < _activeUntil) return string.Format(_data.ActiveText, _activeUntil - now);
            if (now < _readyAt) return string.Format(_data.CooldownText, _readyAt - now);
            return string.Format(_data.ReadyText, TotalDuration, Total);
        }
    }
}
