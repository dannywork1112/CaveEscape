using UnityEngine;

namespace CaveEscape
{
    /// <summary>소리 파일 없이 파형을 계산해 AudioClip을 만든다.</summary>
    public sealed class ClipSynth
    {
        const int Rate = 44100;

        readonly System.Random _rng; // 고정 씨앗이라 실행마다 같은 소리가 난다

        public ClipSynth(int seed) => _rng = new System.Random(seed);

        float Rand() => (float)(_rng.NextDouble() * 2.0 - 1.0);

        float[] Noise(int length, float cutoff)
        {
            var d = new float[length];
            for (int i = 0; i < length; i++) d[i] = Rand();
            if (cutoff > 0f) LowPass(d, cutoff);
            return d;
        }

        static void LowPass(float[] d, float cutoff)
        {
            float rc = 1f / (2f * Mathf.PI * cutoff);
            float dt = 1f / Rate;
            float a = dt / (rc + dt);
            float y = 0f;
            for (int i = 0; i < d.Length; i++)
            {
                y += a * (d[i] - y);
                d[i] = y;
            }
        }

        static AudioClip ToClip(string clipName, float[] d, float level)
        {
            float peak = 0.0001f;
            for (int i = 0; i < d.Length; i++) peak = Mathf.Max(peak, Mathf.Abs(d[i]));
            float scale = level / peak;
            int fade = Mathf.Min(d.Length, Rate / 200);
            for (int i = 0; i < d.Length; i++)
            {
                float tail = i >= d.Length - fade ? (d.Length - i) / (float)fade : 1f;
                d[i] *= scale * tail;
            }

            var clip = AudioClip.Create(clipName, d.Length, 1, Rate, false);
            clip.SetData(d, 0);
            return clip;
        }

        /// <summary>쿵 소리: 내려가는 사인파 + 깎이는 소리(노이즈) + 금속성 울림(배음).</summary>
        public AudioClip Impact(string clipName, float seconds, float f0, float f1, float sineDecay, float noiseCut, float noiseDecay, float crack, float[] partials, float partialDecay)
        {
            var d = new float[(int)(seconds * Rate)];
            float[] noise = Noise(d.Length, noiseCut);
            double phase = 0.0;
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)Rate;
                float f = Mathf.Lerp(f0, f1, 1f - Mathf.Exp(-t * 18f));
                phase += 2.0 * System.Math.PI * f / Rate;
                float v = (float)System.Math.Sin(phase) * Mathf.Exp(-t * sineDecay) * 0.9f;
                v += noise[i] * Mathf.Exp(-t * noiseDecay) * 0.9f;
                v += Rand() * crack * Mathf.Exp(-t * 90f);
                if (partials != null)
                    for (int p = 0; p < partials.Length; p++)
                        v += Mathf.Sin(2f * Mathf.PI * partials[p] * t) * 0.22f * Mathf.Exp(-t * partialDecay);
                d[i] = v;
            }

            return ToClip(clipName, d, 0.9f);
        }

        public AudioClip Whoosh(string clipName, float seconds, float low, float high, float level)
        {
            int n = (int)(seconds * Rate);
            float[] a = Noise(n, high);
            float[] b = Noise(n, low);
            var d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)n;
                float env = Mathf.Sin(Mathf.PI * Mathf.Pow(t, 0.7f));
                d[i] = (a[i] - b[i]) * env * env;
            }

            return ToClip(clipName, d, level);
        }

        /// <summary>올라가거나 내려가는 소리: 주파수가 f0에서 f1로 변하는 사인파에 바람 소리를 섞는다.</summary>
        public AudioClip Sweep(string clipName, float seconds, float f0, float f1, float level)
        {
            int n = (int)(seconds * Rate);
            float[] noise = Noise(n, 2500f);
            var d = new float[n];
            double phase = 0.0;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)n;
                float f = f0 * Mathf.Pow(f1 / f0, t * t);
                phase += 2.0 * System.Math.PI * f / Rate;
                float env = Mathf.Clamp01(t * 12f) * (0.35f + 0.65f * t);
                d[i] = ((float)System.Math.Sin(phase) * 0.7f + noise[i] * 0.5f) * env;
            }

            return ToClip(clipName, d, level);
        }

        public AudioClip Tones(string clipName, float seconds, ToneNote[] notes, float decay, float level)
        {
            var d = new float[(int)(seconds * Rate)];
            foreach (ToneNote note in notes)
            {
                int begin = (int)(note.Start * Rate);
                for (int i = begin; i < d.Length; i++)
                {
                    float t = (i - begin) / (float)Rate;
                    float attack = Mathf.Clamp01(t * 400f);
                    d[i] += (Mathf.Sin(2f * Mathf.PI * note.Frequency * t) + 0.35f * Mathf.Sin(4f * Mathf.PI * note.Frequency * t)) * attack * Mathf.Exp(-t * decay);
                }
            }

            return ToClip(clipName, d, level);
        }

        /// <summary>끊김 없이 이어지는 1초짜리 반복음: 정수 주파수 사인파 + 앞뒤를 섞은 노이즈.</summary>
        public AudioClip Loop(string clipName, HumTone[] hum, float noiseCut, float noiseLevel, float pulseHz, float pulseDepth)
        {
            const int FadeSamples = Rate / 10;
            float[] noise = Noise(Rate + FadeSamples, noiseCut);
            var d = new float[Rate];
            for (int i = 0; i < Rate; i++)
            {
                float t = i / (float)Rate;
                float n = noise[i];
                if (i < FadeSamples)
                {
                    float w = i / (float)FadeSamples;
                    n = noise[i] * w + noise[Rate + i] * (1f - w);
                }

                float v = n * noiseLevel;
                foreach (HumTone tone in hum) v += Mathf.Sin(2f * Mathf.PI * tone.Frequency * t) * tone.Level;
                v *= 1f - pulseDepth + pulseDepth * Mathf.Sin(2f * Mathf.PI * pulseHz * t);
                d[i] = v;
            }

            return ToClip(clipName, d, 0.8f);
        }

        // 데이터(SoundRules)의 값으로 합성한다.
        public AudioClip Impact(string clipName, ImpactSound s) =>
            Impact(clipName, s.Seconds, s.StartFrequency, s.EndFrequency, s.SineDecay, s.NoiseCutoff, s.NoiseDecay, s.Crack, s.Partials, s.PartialDecay);
        public AudioClip Whoosh(string clipName, WhooshSound s) => Whoosh(clipName, s.Seconds, s.Low, s.High, s.Level);
        public AudioClip Sweep(string clipName, SweepSound s) => Sweep(clipName, s.Seconds, s.StartFrequency, s.EndFrequency, s.Level);
        public AudioClip Tones(string clipName, ToneSound s) => Tones(clipName, s.Seconds, s.Notes, s.Decay, s.Level);
        public AudioClip Loop(string clipName, LoopSound s) => Loop(clipName, s.Hum, s.NoiseCutoff, s.NoiseLevel, s.PulseRate, s.PulseDepth);
    }
}
