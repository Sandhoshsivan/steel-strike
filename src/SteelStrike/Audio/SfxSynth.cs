using System;

namespace SteelStrike.Audio;

/// <summary>
/// Generates PCM16 buffers for short SFX entirely in code — no WAV files needed.
/// Uses sine/square/noise oscillators with ADSR-style envelopes.
/// Output is 22050 Hz mono 16-bit little-endian, ready for DynamicSoundEffectInstance.SubmitBuffer.
/// </summary>
public static class SfxSynth
{
    public const int SampleRate = 22050;

    public static byte[] Jump() => Synth(0.18f, (t, u) =>
    {
        // Rising sine sweep: 220 → 780 Hz, strong attack, quick decay.
        float f = Lerp(220f, 780f, u);
        float s = MathF.Sin(2f * MathF.PI * f * t);
        return s * Envelope(u, attack: 0.02f, decay: 0.4f, sustainLevel: 0.4f, release: 0.4f) * 0.55f;
    });

    public static byte[] Dash() => Synth(0.22f, (t, u) =>
    {
        // Low sweep + noise for whoosh
        float f = Lerp(520f, 120f, u);
        float sine = MathF.Sin(2f * MathF.PI * f * t);
        float n = NoiseAt(t * 13.37f) * 0.6f;
        return (sine + n) * 0.5f * Envelope(u, 0.05f, 0.2f, 0.3f, 0.45f);
    });

    public static byte[] Shoot() => Synth(0.09f, (t, u) =>
    {
        // Hard descending square + high-pass noise flavour.
        float f = Lerp(1400f, 260f, u * u);
        float sq = MathF.Sign(MathF.Sin(2f * MathF.PI * f * t));
        float n = NoiseAt(t * 11f) * 0.3f;
        return (sq * 0.35f + n) * Envelope(u, 0.005f, 0.25f, 0.5f, 0.5f);
    });

    public static byte[] Hit() => Synth(0.14f, (t, u) =>
    {
        // Thud: low detuned squares + noise
        float f1 = 90f, f2 = 135f;
        float a = MathF.Sign(MathF.Sin(2f * MathF.PI * f1 * t));
        float b = MathF.Sign(MathF.Sin(2f * MathF.PI * f2 * t));
        float n = NoiseAt(t * 7f) * 0.5f;
        return (a * 0.3f + b * 0.2f + n * 0.5f) * Envelope(u, 0.005f, 0.35f, 0.25f, 0.5f);
    });

    public static byte[] PlayerHurt() => Synth(0.35f, (t, u) =>
    {
        // Dissonant falling pair
        float f1 = Lerp(420f, 90f, u * u);
        float f2 = Lerp(500f, 110f, u * u);
        float s = (MathF.Sin(2f * MathF.PI * f1 * t) + MathF.Sin(2f * MathF.PI * f2 * t)) * 0.4f;
        float n = NoiseAt(t * 3f) * 0.3f;
        return (s + n) * Envelope(u, 0.01f, 0.25f, 0.5f, 0.6f);
    });

    public static byte[] Pickup() => Synth(0.22f, (t, u) =>
    {
        // Bright rising arpeggio C-E-G (523, 659, 784 Hz)
        float f = u < 0.33f ? 523.25f : u < 0.66f ? 659.25f : 783.99f;
        float s = MathF.Sin(2f * MathF.PI * f * t);
        float harm = MathF.Sin(2f * MathF.PI * f * 2 * t) * 0.25f;
        return (s + harm) * Envelope(u, 0.005f, 0.3f, 0.6f, 0.25f) * 0.45f;
    });

    public static byte[] Goal() => Synth(0.9f, (t, u) =>
    {
        // Victory fanfare: 3-note rising chord
        float f = u < 0.25f ? 392f : u < 0.5f ? 523.25f : u < 0.75f ? 659.25f : 783.99f;
        float s = MathF.Sin(2f * MathF.PI * f * t);
        float harm = MathF.Sin(2f * MathF.PI * f * 2 * t) * 0.3f;
        float sub = MathF.Sin(2f * MathF.PI * f * 0.5f * t) * 0.4f;
        return (s + harm + sub) * Envelope(u, 0.01f, 0.2f, 0.8f, 0.35f) * 0.4f;
    });

    public static byte[] MenuMove() => Synth(0.05f, (t, u) =>
    {
        float f = 440f;
        return MathF.Sin(2f * MathF.PI * f * t) * Envelope(u, 0.01f, 0.3f, 0.4f, 0.5f) * 0.25f;
    });

    public static byte[] MenuSelect() => Synth(0.15f, (t, u) =>
    {
        float f = u < 0.5f ? 440f : 660f;
        return MathF.Sin(2f * MathF.PI * f * t) * Envelope(u, 0.01f, 0.3f, 0.5f, 0.4f) * 0.4f;
    });

    public static byte[] Footstep() => Synth(0.05f, (t, u) =>
    {
        // Short noise blip, filtered by fast envelope
        float n = NoiseAt(t * 9f);
        return n * Envelope(u, 0.005f, 0.3f, 0.1f, 0.8f) * 0.35f;
    });

    public static byte[] EnemyShoot() => Synth(0.12f, (t, u) =>
    {
        float f = Lerp(180f, 80f, u);
        float sq = MathF.Sign(MathF.Sin(2f * MathF.PI * f * t));
        float n = NoiseAt(t * 5f) * 0.4f;
        return (sq * 0.3f + n) * Envelope(u, 0.01f, 0.35f, 0.3f, 0.5f);
    });

    // ---------- core helpers ----------

    private static byte[] Synth(float durationSec, Func<float, float, float> sampleFn)
    {
        int samples = (int)(SampleRate * durationSec);
        var buf = new byte[samples * 2];
        for (int i = 0; i < samples; i++)
        {
            float t = i / (float)SampleRate;
            float u = i / (float)samples; // 0..1 progress
            float s = Math.Clamp(sampleFn(t, u), -1f, 1f);
            short pcm = (short)(s * short.MaxValue);
            buf[i * 2] = (byte)(pcm & 0xff);
            buf[i * 2 + 1] = (byte)((pcm >> 8) & 0xff);
        }
        return buf;
    }

    private static float Envelope(float u, float attack, float decay, float sustainLevel, float release)
    {
        // u is 0..1 across the whole clip. Split into ADSR segments whose lengths sum to 1.
        float sustainLen = 1f - (attack + decay + release);
        if (sustainLen < 0f) sustainLen = 0f;
        if (u < attack) return u / attack;                                      // A
        u -= attack;
        if (u < decay) return 1f + (sustainLevel - 1f) * (u / decay);           // D
        u -= decay;
        if (u < sustainLen) return sustainLevel;                                 // S
        u -= sustainLen;
        return sustainLevel * (1f - u / MathF.Max(release, 0.0001f));            // R
    }

    private static float Lerp(float a, float b, float t) => a + (b - a) * Math.Clamp(t, 0f, 1f);

    // Deterministic pseudo-noise so SFX sound consistent across runs.
    private static float NoiseAt(float x)
    {
        // Wang hash-ish → scaled to [-1..1]
        uint u = unchecked((uint)(x * 131071f));
        u = (u ^ 61u) ^ (u >> 16);
        u *= 9u;
        u = u ^ (u >> 4);
        u *= 0x27d4eb2du;
        u = u ^ (u >> 15);
        return ((u & 0xffff) / 32767.5f) - 1f;
    }
}
