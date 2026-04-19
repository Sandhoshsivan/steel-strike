using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;

namespace SteelStrike.Audio;

public enum Sfx { Jump, Dash, Shoot, Hit, PlayerHurt, Pickup, Goal, MenuMove, MenuSelect, Footstep, EnemyShoot }

/// <summary>
/// Runtime audio — everything is synthesised from code at startup, no WAV files.
/// SFX use SoundEffect (pooled, supports volume + pan). Music uses DynamicSoundEffectInstance
/// with a single looping procedural buffer.
/// </summary>
public sealed class AudioManager : IDisposable
{
    private readonly Dictionary<Sfx, SoundEffect> _sfx = new();
    private DynamicSoundEffectInstance? _music;
    private byte[] _musicBuffer = Array.Empty<byte>();

    public float MasterVolume { get; set; } = 0.8f;
    public float SfxVolume { get; set; } = 0.9f;
    public float MusicVolume { get; set; } = 0.35f;

    private readonly Dictionary<Sfx, float> _lastPlayed = new();

    public AudioManager()
    {
        _sfx[Sfx.Jump]       = SoundEffect.FromStream(ToWavStream(SfxSynth.Jump()));
        _sfx[Sfx.Dash]       = SoundEffect.FromStream(ToWavStream(SfxSynth.Dash()));
        _sfx[Sfx.Shoot]      = SoundEffect.FromStream(ToWavStream(SfxSynth.Shoot()));
        _sfx[Sfx.Hit]        = SoundEffect.FromStream(ToWavStream(SfxSynth.Hit()));
        _sfx[Sfx.PlayerHurt] = SoundEffect.FromStream(ToWavStream(SfxSynth.PlayerHurt()));
        _sfx[Sfx.Pickup]     = SoundEffect.FromStream(ToWavStream(SfxSynth.Pickup()));
        _sfx[Sfx.Goal]       = SoundEffect.FromStream(ToWavStream(SfxSynth.Goal()));
        _sfx[Sfx.MenuMove]   = SoundEffect.FromStream(ToWavStream(SfxSynth.MenuMove()));
        _sfx[Sfx.MenuSelect] = SoundEffect.FromStream(ToWavStream(SfxSynth.MenuSelect()));
        _sfx[Sfx.Footstep]   = SoundEffect.FromStream(ToWavStream(SfxSynth.Footstep()));
        _sfx[Sfx.EnemyShoot] = SoundEffect.FromStream(ToWavStream(SfxSynth.EnemyShoot()));
    }

    /// <summary>Play an SFX with a min-gap guard so rapid events (like shots) don't stack painfully.</summary>
    public void Play(Sfx sfx, float volume = 1f, float pitch = 0f, float pan = 0f, float minGapSec = 0.02f)
    {
        if (!_sfx.TryGetValue(sfx, out var effect)) return;
        // Guard: avoid playing the same sfx more than once per minGapSec
        float now = (float)DateTime.UtcNow.Ticks / TimeSpan.TicksPerSecond;
        if (_lastPlayed.TryGetValue(sfx, out var last) && now - last < minGapSec) return;
        _lastPlayed[sfx] = now;

        var inst = effect.CreateInstance();
        inst.Volume = Math.Clamp(volume * SfxVolume * MasterVolume, 0f, 1f);
        inst.Pitch = Math.Clamp(pitch, -1f, 1f);
        inst.Pan = Math.Clamp(pan, -1f, 1f);
        inst.Play();
    }

    public void StartMusic()
    {
        if (_music is not null) return;
        _music = new DynamicSoundEffectInstance(MusicSynth.SampleRate, AudioChannels.Mono);
        _musicBuffer = MusicSynth.CreateAmbientLoop();
        _music.Volume = Math.Clamp(MusicVolume * MasterVolume, 0f, 1f);
        _music.BufferNeeded += (_, _) =>
        {
            if (_music is null) return;
            _music.SubmitBuffer(_musicBuffer);
        };
        // Pre-fill enough so playback never starves
        _music.SubmitBuffer(_musicBuffer);
        _music.SubmitBuffer(_musicBuffer);
        _music.Play();
    }

    public void StopMusic()
    {
        _music?.Stop();
        _music?.Dispose();
        _music = null;
    }

    public void UpdateMusicVolume()
    {
        if (_music is null) return;
        _music.Volume = Math.Clamp(MusicVolume * MasterVolume, 0f, 1f);
    }

    public void Dispose()
    {
        StopMusic();
        foreach (var e in _sfx.Values) e.Dispose();
        _sfx.Clear();
    }

    // ---------- helpers ----------

    /// <summary>
    /// Wrap a raw PCM16 mono buffer in a minimal WAV header so SoundEffect.FromStream accepts it.
    /// </summary>
    private static System.IO.Stream ToWavStream(byte[] pcm16)
    {
        const int channels = 1, sampleRate = SfxSynth.SampleRate, bitsPerSample = 16;
        int byteRate = sampleRate * channels * bitsPerSample / 8;
        int blockAlign = channels * bitsPerSample / 8;
        int dataSize = pcm16.Length;

        var ms = new System.IO.MemoryStream();
        using (var w = new System.IO.BinaryWriter(ms, System.Text.Encoding.ASCII, leaveOpen: true))
        {
            w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
            w.Write(36 + dataSize);
            w.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
            w.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
            w.Write(16);                    // fmt chunk size
            w.Write((short)1);              // PCM
            w.Write((short)channels);
            w.Write(sampleRate);
            w.Write(byteRate);
            w.Write((short)blockAlign);
            w.Write((short)bitsPerSample);
            w.Write(System.Text.Encoding.ASCII.GetBytes("data"));
            w.Write(dataSize);
            w.Write(pcm16);
        }
        ms.Position = 0;
        return ms;
    }
}
