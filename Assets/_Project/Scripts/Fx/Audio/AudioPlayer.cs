using UnityEngine;

namespace CaveEscape
{
    /// <summary>오디오 소스 묶음. 한 번 내는 소리는 돌려 쓰고, 반복음은 전용 소스를 둔다.</summary>
    public sealed class AudioPlayer
    {
        /// <summary>전체 음량.</summary>
        public static float Master => GameData.Sound.MasterVolume;

        readonly Transform _parent;
        readonly AudioSource[] _pool;
        int _next;

        public AudioSource VacuumSource { get; }
        public AudioSource BlowSource { get; }

        public AudioPlayer(Transform parent, SoundBank sounds)
        {
            _parent = parent;
            SoundRules rules = GameData.Sound;
            _pool = new AudioSource[rules.PoolSize];
            for (int i = 0; i < _pool.Length; i++)
            {
                var go = new GameObject("Fx Audio " + i);
                go.transform.SetParent(parent, false);
                var source = go.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.minDistance = rules.MinDistance;
                source.maxDistance = rules.MaxDistance;
                source.rolloffMode = AudioRolloffMode.Linear;
                _pool[i] = source;
            }

            VacuumSource = MakeLoop("Fx Vacuum", sounds.VacuumLoop);
            BlowSource = MakeLoop("Fx Blow", sounds.BlowLoop);
        }

        AudioSource MakeLoop(string objectName, AudioClip clip)
        {
            var go = new GameObject(objectName);
            go.transform.SetParent(_parent, false);
            var source = go.AddComponent<AudioSource>();
            source.clip = clip;
            source.loop = true;
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.volume = 0f;
            return source;
        }

        public void Play(AudioClip clip, Vector3 position, float volume, float pitch, float spatial)
        {
            if (clip == null) return;
            AudioSource source = _pool[_next];
            _next = (_next + 1) % _pool.Length;
            source.transform.position = position;
            source.spatialBlend = spatial;
            source.pitch = Mathf.Max(0.3f, pitch);
            source.volume = Mathf.Clamp01(volume * Master);
            source.clip = clip;
            source.Play();
        }
    }
}
