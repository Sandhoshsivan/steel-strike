using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SteelStrike.Graphics;

/// <summary>
/// Renders hand-authored pixel-art from string arrays.
/// Each row is a string where each character maps to a palette color.
/// '.' is always transparent.  Other chars are looked up in the palette.
/// Provides horizontal-flip rendering for dir-dependent draws.
/// </summary>
public sealed class PixelArtSprite
{
    public string[] Rows { get; }
    public IReadOnlyDictionary<char, Color> Palette { get; }
    public int Width { get; }
    public int Height { get; }
    public int AnchorX { get; }     // x offset inside the sprite where hero's feet align (0 = left)
    public int AnchorY { get; }     // y offset where hero's feet align (0 = top, height-1 = bottom)

    public PixelArtSprite(string[] rows, IReadOnlyDictionary<char, Color> palette, int anchorX, int anchorY)
    {
        Rows = rows;
        Palette = palette;
        Height = rows.Length;
        Width = rows.Length == 0 ? 0 : rows[0].Length;
        AnchorX = anchorX;
        AnchorY = anchorY;
    }

    public void Draw(SpriteBatch sb, Texture2D pixel, int feetX, int feetY, int scale = 1, bool flipX = false, Color tint = default)
    {
        if (tint == default) tint = Color.White;
        int originX = feetX - AnchorX * scale;
        int originY = feetY - AnchorY * scale;

        for (int y = 0; y < Height; y++)
        {
            var row = Rows[y];
            for (int x = 0; x < row.Length; x++)
            {
                char ch = row[x];
                if (ch == '.' || ch == ' ') continue;
                if (!Palette.TryGetValue(ch, out var col)) continue;

                int drawX = flipX ? (Width - 1 - x) : x;
                int rx = originX + drawX * scale;
                int ry = originY + y * scale;
                var c = new Color(
                    (int)(col.R * tint.R / 255),
                    (int)(col.G * tint.G / 255),
                    (int)(col.B * tint.B / 255),
                    (int)(col.A * tint.A / 255));
                sb.Draw(pixel, new Rectangle(rx, ry, scale, scale), c);
            }
        }
    }
}
