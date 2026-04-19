using System;
using System.IO;
using Microsoft.Xna.Framework.Media;

namespace SteelStrike.Audio;

/// <summary>Play a real OGG music file via MonoGame's MediaPlayer.</summary>
public static class OggMusic
{
    public static Song? Load(string relativePath)
    {
        var full = Path.Combine(AppContext.BaseDirectory, "Content", "assets", relativePath);
        if (!File.Exists(full)) return null;
        try
        {
            return Song.FromUri(Path.GetFileNameWithoutExtension(full), new Uri(full));
        }
        catch (Exception)
        {
            return null;
        }
    }

    public static void PlayLoop(string relativePath, float volume = 0.5f)
    {
        var song = Load(relativePath);
        if (song is null) return;
        MediaPlayer.IsRepeating = true;
        MediaPlayer.Volume = volume;
        MediaPlayer.Play(song);
    }

    public static void Stop() => MediaPlayer.Stop();
}
