using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework.Graphics;

namespace SteelStrike.Graphics;

/// <summary>
/// Runtime loader for PNG assets copied to the app's output directory.
/// Bypasses the MGCB Content Pipeline — just opens the file and calls Texture2D.FromStream.
/// Caches loaded textures so repeat loads are free.
/// </summary>
public sealed class AssetLoader
{
    private readonly GraphicsDevice _gd;
    private readonly Dictionary<string, Texture2D> _cache = new();
    private readonly string _baseDir;

    public AssetLoader(GraphicsDevice gd)
    {
        _gd = gd;
        _baseDir = AppContext.BaseDirectory;
    }

    /// <summary>Load a PNG relative to Content/assets/. Returns null if file missing.</summary>
    public Texture2D? Load(string relativePath)
    {
        if (_cache.TryGetValue(relativePath, out var cached)) return cached;

        var fullPath = Path.Combine(_baseDir, "Content", "assets", relativePath);
        if (!File.Exists(fullPath)) return null;

        using var fs = File.OpenRead(fullPath);
        var tex = Texture2D.FromStream(_gd, fs);
        _cache[relativePath] = tex;
        return tex;
    }

    public Texture2D Require(string relativePath)
    {
        var tex = Load(relativePath);
        if (tex is null)
            throw new FileNotFoundException($"Asset not found: {relativePath} (looked under {_baseDir}/Content/assets/)");
        return tex;
    }

    /// <summary>Load a sequence of numbered frames. basePath should contain '{0}' for the 1-indexed frame number.</summary>
    public Texture2D[] LoadFrames(string pathTemplate, int count)
    {
        var frames = new Texture2D[count];
        for (int i = 0; i < count; i++) frames[i] = Require(string.Format(pathTemplate, i + 1));
        return frames;
    }
}
