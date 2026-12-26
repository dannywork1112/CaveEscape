using UnityEngine;

namespace CaveEscape
{
    /// <summary>연출 클래스가 함께 쓰는 출력 장치 묶음(소리, 입자, 화면).</summary>
    public sealed class FxContext
    {
        public SoundBank Sounds { get; }
        public AudioPlayer Audio { get; }
        public FxParticles Particles { get; }
        public RubbleEmitter Rubble { get; }
        public FxMood Mood { get; } = new FxMood();
        public ScreenShake Shake { get; } = new ScreenShake();
        public CameraLensFx Lens { get; }
        public HitLightFlash HitLight { get; }
        public ScreenOverlay Overlay { get; }

        public FxContext(Transform owner, RuntimeResources resources)
        {
            Sounds = new SoundBank(resources);
            Audio = new AudioPlayer(owner, Sounds);
            Particles = new FxParticles(owner, resources);
            Rubble = new RubbleEmitter(Particles);
            Lens = new CameraLensFx(owner, resources);
            HitLight = new HitLightFlash(owner);
            Overlay = new ScreenOverlay(resources);
        }

        /// <summary>위치가 없는 소리를 낼 곳(카메라).</summary>
        public Vector3 Ear => Camera.main != null ? Camera.main.transform.position : Vector3.zero;

        /// <summary>카메라 앞 distance m 지점.</summary>
        public Vector3 Ahead(float distance) =>
            Ear + (Camera.main != null ? Camera.main.transform.forward * distance : Vector3.forward);

        /// <summary>2D 소리.</summary>
        public void PlayUi(AudioClip clip, float volume, float pitch = 1f) => Audio.Play(clip, Ear, volume, pitch, 0f);

        public void Apply(in ScreenImpulse impulse)
        {
            if (impulse.FlashAlpha > 0f) Overlay.Flash(impulse.Flash, impulse.FlashAlpha);
            if (impulse.Trauma > 0f) Shake.AddTrauma(impulse.Trauma, impulse.TraumaCap);
            if (impulse.Kick > 0f) Shake.Kick(impulse.Kick);
            Lens.Pulse(impulse.Fov, impulse.Lens, impulse.Chroma);
            if (impulse.Rumble > 0f) Shake.Rumble(impulse.Rumble);
        }
    }
}
