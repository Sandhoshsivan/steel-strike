using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace SteelStrike.Levels;

public enum TileKind : byte
{
    Empty = 0,
    Solid = 1,
    OneWay = 2,  // Jump-through platform
    Spike = 3,
}

/// <summary>
/// A uniform grid of tiles. Coordinates in tiles; pixel queries translate via TileSize.
/// </summary>
public sealed class TileGrid
{
    public int Width { get; }
    public int Height { get; }
    public int TileSize { get; }
    private readonly TileKind[] _tiles;

    public TileGrid(int width, int height, int tileSize)
    {
        Width = width;
        Height = height;
        TileSize = tileSize;
        _tiles = new TileKind[width * height];
    }

    public TileKind Get(int tx, int ty)
    {
        if (tx < 0 || tx >= Width || ty < 0 || ty >= Height) return TileKind.Solid;
        return _tiles[ty * Width + tx];
    }

    public void Set(int tx, int ty, TileKind kind)
    {
        if (tx < 0 || tx >= Width || ty < 0 || ty >= Height) return;
        _tiles[ty * Width + tx] = kind;
    }

    public bool IsSolid(int tx, int ty)
    {
        var k = Get(tx, ty);
        return k == TileKind.Solid;
    }

    public bool IsOneWay(int tx, int ty) => Get(tx, ty) == TileKind.OneWay;
    public bool IsSpike(int tx, int ty) => Get(tx, ty) == TileKind.Spike;

    public Rectangle WorldBounds => new(0, 0, Width * TileSize, Height * TileSize);

    /// <summary>
    /// Enumerate solid tile rectangles that a given world-space AABB overlaps (broad-phase).
    /// </summary>
    public IEnumerable<(Rectangle Rect, TileKind Kind)> OverlappingTiles(Rectangle worldAabb)
    {
        int minTx = worldAabb.Left / TileSize;
        int maxTx = (worldAabb.Right - 1) / TileSize;
        int minTy = worldAabb.Top / TileSize;
        int maxTy = (worldAabb.Bottom - 1) / TileSize;

        for (int ty = minTy; ty <= maxTy; ty++)
        {
            for (int tx = minTx; tx <= maxTx; tx++)
            {
                var kind = Get(tx, ty);
                if (kind == TileKind.Empty) continue;
                var rect = new Rectangle(tx * TileSize, ty * TileSize, TileSize, TileSize);
                yield return (rect, kind);
            }
        }
    }
}
