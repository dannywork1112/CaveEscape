using UnityEngine;

namespace CaveEscape
{
    /// <summary>청소기 소리와 흡입·분출 입자.</summary>
    public sealed class VacuumFx
    {
        readonly FxContext _fx;
        float _nextPop, _nextFull, _suckAccumulated, _blowAccumulated;
        int _previousStored;

        public VacuumFx(FxContext fx) => _fx = fx;

        /// <summary>매 프레임 부른다.</summary>
        public void Update(bool suck, bool blow, float fill, int stored, int capacity, Vector3 nozzle, Vector3 forward, float range, float angleDeg)
        {
            VacuumFxRules r = GameData.VacuumFx;
            float dt = Time.unscaledDeltaTime;
            Transform cam = Camera.main != null ? Camera.main.transform : null;
            Vector3 eye = cam != null ? cam.position : nozzle;
            bool full = capacity > 0 && stored >= capacity;

            // 흡입 소리: 켜면 서서히 커지고, 탱크가 찰수록 음이 올라간다.
            float suckTarget = suck ? r.SuckVolume.x + r.SuckVolume.y * fill : 0f;
            _fx.Audio.VacuumSource.volume = Mathf.MoveTowards(_fx.Audio.VacuumSource.volume, suckTarget * AudioPlayer.Master, dt * r.SuckFadeSpeed);
            _fx.Audio.VacuumSource.pitch = Mathf.Lerp(_fx.Audio.VacuumSource.pitch, r.SuckPitch.x + r.SuckPitch.y * fill + (full ? r.FullPitchBonus : 0f), dt * r.PitchFollow);
            if (suck && !_fx.Audio.VacuumSource.isPlaying) _fx.Audio.VacuumSource.Play();
            else if (!suck && _fx.Audio.VacuumSource.volume < r.StopBelow && _fx.Audio.VacuumSource.isPlaying) _fx.Audio.VacuumSource.Stop();

            // 내뿜는 소리
            _fx.Audio.BlowSource.volume = Mathf.MoveTowards(_fx.Audio.BlowSource.volume, blow ? r.BlowVolume * AudioPlayer.Master : 0f, dt * r.BlowFadeSpeed);
            if (blow && !_fx.Audio.BlowSource.isPlaying) _fx.Audio.BlowSource.Play();
            else if (!blow && _fx.Audio.BlowSource.volume < r.StopBelow && _fx.Audio.BlowSource.isPlaying) _fx.Audio.BlowSource.Stop();

            // 새로 들어온 조각마다 톡 소리
            if (suck && stored > _previousStored && Time.unscaledTime >= _nextPop)
            {
                int d = Mathf.Min(stored - _previousStored, r.PopPerFrame);
                for (int i = 0; i < d; i++) _fx.Audio.Play(_fx.Sounds.Pop, nozzle, r.PopVolume, Random.Range(r.PopPitch.x, r.PopPitch.y), 0f);
                _nextPop = Time.unscaledTime + r.PopInterval;
                _fx.Particles.Puff(nozzle, Vector3.zero, r.PopPuff.x, r.PopPuff.y, r.PopPuffColor, r.PopPuffCount);
            }
            _previousStored = stored;

            // 가득 찼는데 계속 빨면 경고음
            if (suck && full && Time.unscaledTime >= _nextFull)
            {
                _fx.Audio.Play(_fx.Sounds.Full, nozzle, r.FullVolume, 1f, 0f);
                _nextFull = Time.unscaledTime + r.FullInterval;
            }

            // 흡입 줄기: 원뿔 안에서 입구로 빨려 드는 빛줄기
            if (suck)
            {
                _suckAccumulated += (full ? r.StreamFullRate : r.StreamRate) * dt;
                int n = (int)_suckAccumulated;
                _suckAccumulated -= n;
                Vector3 f = forward.sqrMagnitude > 0.01f ? forward.normalized : Vector3.forward;
                Vector3 right = Vector3.Cross(Vector3.up, f);
                if (right.sqrMagnitude < 0.001f) right = Vector3.right;
                right.Normalize();
                Vector3 up = Vector3.Cross(f, right);
                float maxDist = Mathf.Min(range, r.StreamMaxDistance);
                float tan = Mathf.Tan(Mathf.Clamp(angleDeg, 1f, r.StreamMaxAngle) * Mathf.Deg2Rad);
                for (int i = 0; i < n; i++)
                {
                    float dist = Random.Range(r.StreamStart, Mathf.Max(r.StreamMinFar, maxDist));
                    Vector2 o = Random.insideUnitCircle.normalized * dist * tan * Random.Range(r.StreamSpread.x, r.StreamSpread.y);
                    Vector3 pos = eye + f * dist + right * o.x + up * o.y;
                    Vector3 to = nozzle - pos;
                    float speed = Random.Range(r.StreamSpeed.x, r.StreamSpeed.y);
                    var e = new ParticleSystem.EmitParams
                    {
                        position = pos,
                        velocity = to.normalized * speed,
                        startLifetime = Mathf.Max(r.StreamMinLife, to.magnitude / speed),
                        startSize = Random.Range(r.StreamSize.x, r.StreamSize.y),
                        startColor = full ? r.StreamFullColor : r.StreamColor,
                    };
                    _fx.Particles.Stream.Emit(e, 1);
                }
            }

            // 내뿜는 연기
            if (blow)
            {
                _blowAccumulated += r.BlowRate * dt;
                int n = (int)_blowAccumulated;
                _blowAccumulated -= n;
                Vector3 f = forward.sqrMagnitude > 0.01f ? forward.normalized : Vector3.forward;
                for (int i = 0; i < n; i++)
                    _fx.Particles.Puff(nozzle, (f + Random.insideUnitSphere * r.BlowScatter) * Random.Range(r.BlowSpeed.x, r.BlowSpeed.y), r.BlowPuff.x, r.BlowPuff.y, r.BlowColor, 1);
            }
        }
    }
}
