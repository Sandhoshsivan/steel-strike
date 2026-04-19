using System;

namespace SteelStrike.Audio;

/// <summary>
/// NES-style chiptune generator. Two pulse channels (square waves) + triangle bass + noise drums.
/// 8-step pattern, two-bar loop, driving action feel like Contra / Mega Man.
/// Output is PCM16 mono 22050 Hz.
/// </summary>
public static class MusicSynth
{
    public const int SampleRate = 22050;

    // A minor scale over two octaves (MIDI-style semitone offsets from A3 = 220Hz)
    private static float Midi(int semitonesFromA3) => 220f * MathF.Pow(2f, semitonesFromA3 / 12f);

    // Lead melody — 32 sixteenth-notes (2 bars at 4/4, 16ths).
    // -1 = rest. Numbers are semitones from A3 (A4 = 12, A5 = 24, etc).
    private static readonly int[] Lead = {
        12, 12, 15, 12,  17, 15, 12, -1,
        10, 10, 12, 10,  14, 12, 10, -1,
        12, 15, 19, 17,  15, 12, 10, 12,
        15, 17, 19, 20,  19, 17, 15, 12,
    };

    // Bass — half the speed of the lead (one note per 2 sixteenths)
    private static readonly int[] Bass = {
        0, -1, 0, -1,  3, -1, 0, -1,
        -2, -1, -2, -1,  2, -1, -2, -1,
        0, -1, 0, -1,  5, -1, 3, -1,
        0, -1, 0, -1,  -2, -1, 0, -1,
    };

    // Drum pattern: 0 = kick, 1 = snare, 2 = hat, -1 = rest. One entry per 16th.
    private static readonly int[] Drums = {
        0, 2, 2, 2,  1, 2, 2, 2,
        0, 2, 0, 2,  1, 2, 2, 2,
        0, 2, 2, 2,  1, 2, 2, 2,
        0, 2, 0, 2,  1, 2, 1, 2,
    };

    public static byte[] CreateAmbientLoop(float bpm = 140f)
    {
        float secondsPerBeat = 60f / bpm;
        float secondsPerStep = secondsPerBeat / 4f;       // 16th notes
        int stepCount = Lead.Length;
        float totalSec = secondsPerStep * stepCount;
        int totalSamples = (int)(SampleRate * totalSec);
        var mix = new float[totalSamples];

        RenderPulse(mix, Lead, secondsPerStep, gain: 0.22f, duty: 0.5f, octave: 1);
        RenderPulse(mix, Lead, secondsPerStep, gain: 0.12f, duty: 0.25f, octave: 2);    // thinner harmony layer
        RenderTriangleBass(mix, Bass, secondsPerStep, gain: 0.30f);
        RenderDrums(mix, Drums, secondsPerStep, gain: 0.35f);

        return ToPcm16(mix);
    }

    private static void RenderPulse(float[] mix, int[] pattern, float secondsPerStep, float gain, float duty, int octave)
    {
        int samplesPerStep = (int)(SampleRate * secondsPerStep);
        for (int step = 0; step < pattern.Length; step++)
        {
            int note = pattern[step];
            if (note < 0) continue;
            float f = Midi(note + 12 * octave);
            int start = step * samplesPerStep;
            int end = Math.Min(mix.Length, start + (int)(samplesPerStep * 0.95f));
            for (int i = start; i < end; i++)
            {
                float localT = (i - start) / (float)SampleRate;
                float u = (i - start) / (float)(end - start);
                float env = PulseEnvelope(u);
                float phase = (localT * f) % 1f;
                float s = phase < duty ? 1f : -1f;
                mix[i] += s * env * gain;
            }
        }
    }

    private static void RenderTriangleBass(float[] mix, int[] pattern, float secondsPerStep, float gain)
    {
        int samplesPerStep = (int)(SampleRate * secondsPerStep);
        for (int step = 0; step < pattern.Length; step++)
        {
            int note = pattern[step];
            if (note < 0) continue;
            float f = Midi(note - 12);  // one octave down for bass
            int start = step * samplesPerStep;
            int end = Math.Min(mix.Length, start + (int)(samplesPerStep * 1.8f));
            for (int i = start; i < end; i++)
            {
                float localT = (i - start) / (float)SampleRate;
                float u = (i - start) / (float)(end - start);
                float env = BassEnvelope(u);
                float phase = (localT * f) % 1f;
                float tri = phase < 0.5f ? (phase * 4f - 1f) : (3f - phase * 4f);
                mix[i] += tri * env * gain;
            }
        }
    }

    private static void RenderDrums(float[] mix, int[] pattern, float secondsPerStep, float gain)
    {
        int samplesPerStep = (int)(SampleRate * secondsPerStep);
        var rng = new Random(12345);
        for (int step = 0; step < pattern.Length; step++)
        {
            int drum = pattern[step];
            if (drum < 0) continue;
            int start = step * samplesPerStep;
            int durSamples = drum switch
            {
                0 => (int)(0.12f * SampleRate),   // kick
                1 => (int)(0.09f * SampleRate),   // snare
                2 => (int)(0.025f * SampleRate),  // hat
                _ => 0
            };
            int end = Math.Min(mix.Length, start + durSamples);
            for (int i = start; i < end; i++)
            {
                float localT = (i - start) / (float)SampleRate;
                float u = (i - start) / (float)(end - start);
                float env = MathF.Pow(1f - u, 2f);
                float s;
                switch (drum)
                {
                    case 0: // kick: low sine sweep
                        float kickF = 120f - 100f * u;
                        s = MathF.Sin(2f * MathF.PI * kickF * localT);
                        mix[i] += s * env * gain;
                        break;
                    case 1: // snare: noise + mid tone
                        float noise = (float)(rng.NextDouble() * 2 - 1);
                        float tone = MathF.Sin(2f * MathF.PI * 220f * localT);
                        mix[i] += (noise * 0.6f + tone * 0.3f) * env * gain * 0.9f;
                        break;
                    case 2: // hat: brief noise
                        float hatN = (float)(rng.NextDouble() * 2 - 1);
                        mix[i] += hatN * env * gain * 0.35f;
                        break;
                }
            }
        }
    }

    private static float PulseEnvelope(float u)
    {
        if (u < 0.03f) return u / 0.03f;           // attack
        if (u > 0.85f) return (1f - u) / 0.15f;    // release
        return 1f;                                  // sustain
    }

    private static float BassEnvelope(float u)
    {
        if (u < 0.02f) return u / 0.02f;
        return MathF.Pow(1f - u, 0.7f);
    }

    private static byte[] ToPcm16(float[] mix)
    {
        var buf = new byte[mix.Length * 2];
        for (int i = 0; i < mix.Length; i++)
        {
            float s = Math.Clamp(mix[i], -1f, 1f);
            short pcm = (short)(s * short.MaxValue);
            buf[i * 2] = (byte)(pcm & 0xff);
            buf[i * 2 + 1] = (byte)((pcm >> 8) & 0xff);
        }
        return buf;
    }
}
