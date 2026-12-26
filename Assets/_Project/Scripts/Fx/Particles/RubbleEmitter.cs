using UnityEngine;

namespace CaveEscape
{
    /// <summary>큰 타격 뒤 잠시 동안 암벽에서 돌가루와 자갈을 떨어뜨린다.</summary>
    public sealed class RubbleEmitter
    {
        readonly FxParticles _particles;
        float _end, _length = 1f, _rate, _accumulated;
        Vector3 _point, _normal = Vector3.up;
        Color _color = Color.gray;

        public RubbleEmitter(FxParticles particles) => _particles = particles;

        public void Start(Vector3 point, Vector3 normal, Color wall, float rate, float seconds)
        {
            _point = point;
            _normal = normal;
            _color = wall;
            _rate = Mathf.Max(rate, Time.unscaledTime < _end ? _rate : 0f);
            _length = seconds;
            _end = Time.unscaledTime + seconds;
        }

        public void Update(float dt)
        {
            float now = Time.unscaledTime;
            if (_end <= now) return;

            _accumulated += _rate * Mathf.Clamp01((_end - now) / _length) * dt;
            int count = (int)_accumulated;
            _accumulated -= count;
            for (int i = 0; i < count; i++) _particles.Rubble(_point, _normal, _color);
        }
    }
}
