using UnityEngine;

namespace CaveEscape
{
    /// <summary>효과음 목록. 소리를 바꾸려면 여기의 수치만 고친다.</summary>
    public sealed class SoundBank
    {
        readonly AudioClip[] _hits; // 1부터: 흙, 바위, 화강암, 광맥
        public AudioClip Clang { get; }
        public AudioClip Boom { get; }
        public AudioClip Riser { get; }
        public AudioClip Burst { get; }
        public AudioClip Rumble { get; }
        public AudioClip Power { get; }
        public AudioClip SwingLight { get; }
        public AudioClip SwingHeavy { get; }
        public AudioClip Pop { get; }
        public AudioClip Coin { get; }
        public AudioClip Chime { get; }
        public AudioClip Buy { get; }
        public AudioClip Deny { get; }
        public AudioClip Full { get; }
        public AudioClip VacuumLoop { get; }
        public AudioClip BlowLoop { get; }

        /// <summary>벽 종류(1~4)의 타격음.</summary>
        public AudioClip Hit(int tier) => _hits[Mathf.Clamp(tier, 1, _hits.Length - 1)];

        public SoundBank(RuntimeResources resources)
        {
            SoundRules r = GameData.Sound;
            var synth = new ClipSynth(r.Seed);
            WallTier[] tiers = GameData.CaveTerrain.Tiers;
            _hits = new AudioClip[tiers.Length + 1];
            for (int i = 0; i < tiers.Length; i++)
                _hits[i + 1] = resources.Own(synth.Impact("hit_" + tiers[i].Name, tiers[i].HitSound));
            Clang = resources.Own(synth.Impact("clang", r.Clang));
            Boom = resources.Own(synth.Impact("boom", r.Boom));
            Riser = resources.Own(synth.Sweep("riser", r.Riser));
            Burst = resources.Own(synth.Impact("burst", r.Burst));
            Rumble = resources.Own(synth.Impact("rumble", r.Rumble));
            Power = resources.Own(synth.Tones("power", r.Power));
            SwingLight = resources.Own(synth.Whoosh("swing_light", r.SwingLight));
            SwingHeavy = resources.Own(synth.Whoosh("swing_heavy", r.SwingHeavy));
            Pop = resources.Own(synth.Tones("pop", r.Pop));
            Coin = resources.Own(synth.Tones("coin", r.Coin));
            Chime = resources.Own(synth.Tones("chime", r.Chime));
            Buy = resources.Own(synth.Tones("buy", r.Buy));
            Deny = resources.Own(synth.Tones("deny", r.Deny));
            Full = resources.Own(synth.Tones("full", r.Full));
            VacuumLoop = resources.Own(synth.Loop("vacuum_loop", r.VacuumLoop));
            BlowLoop = resources.Own(synth.Loop("blow_loop", r.BlowLoop));
        }
    }
}
