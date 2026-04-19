using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SteelStrike.Levels;

namespace SteelStrike.Graphics;

/// <summary>
/// Metal Slug desert mission tile set: stacked sandbag walls, sand floor,
/// barbed-wire spikes, wooden crates. Chunky pixel-art style, no gradients.
/// </summary>
public sealed class DesertTileRenderer
{
    private readonly Texture2D _pixel;

    public DesertTileRenderer(Texture2D pixel) => _pixel = pixel;

    public void Draw(SpriteBatch sb, TileGrid grid, Rectangle viewWorldBounds)
    {
        int ts = grid.TileSize;
        int pad = ts * 2;
        int minTx = Math.Max(0, (viewWorldBounds.Left - pad) / ts);
        int maxTx = Math.Min(grid.Width - 1, (viewWorldBounds.Right + pad) / ts);
        int minTy = Math.Max(0, (viewWorldBounds.Top - pad) / ts);
        int maxTy = Math.Min(grid.Height - 1, (viewWorldBounds.Bottom + pad) / ts);

        for (int ty = minTy; ty <= maxTy; ty++)
        for (int tx = minTx; tx <= maxTx; tx++)
        {
            var k = grid.Get(tx, ty);
            if (k == TileKind.Empty) continue;
            var rect = new Rectangle(tx * ts, ty * ts, ts, ts);
            switch (k)
            {
                case TileKind.Solid: DrawSandbag(sb, grid, tx, ty, rect); break;
                case TileKind.OneWay: DrawCrate(sb, rect); break;
                case TileKind.Spike: DrawBarbedWire(sb, rect); break;
            }
        }
    }

    private void DrawSandbag(SpriteBatch sb, TileGrid grid, int tx, int ty, Rectangle rect)
    {
        // Sandbags stacked. Each 32x32 tile = 2 bags (top row + bottom row).
        var bag = new Color(164, 132, 78);
        var bagLight = new Color(208, 176, 116);
        var bagDark = new Color(100, 76, 42);
        var rope = new Color(72, 52, 28);
        var sand = new Color(218, 188, 128);
        var sandShadow = new Color(168, 136, 78);

        bool topExposed = !grid.IsSolid(tx, ty - 1) && grid.Get(tx, ty - 1) != TileKind.OneWay;

        // Sand is behind (back fill)
        sb.Draw(_pixel, rect, sand);
        sb.Draw(_pixel, new Rectangle(rect.X, rect.Bottom - 4, rect.Width, 4), sandShadow);

        // Top sandbag
        DrawOneBag(sb, rect.X + 2, rect.Y + 2, rect.Width - 4, (rect.Height - 4) / 2 - 1, bag, bagLight, bagDark, rope);
        // Bottom sandbag, offset by half width (staggered)
        DrawOneBag(sb, rect.X - (rect.Width / 2) + 2, rect.Y + rect.Height / 2 + 1,
                   rect.Width - 4, (rect.Height - 4) / 2 - 1, bag, bagLight, bagDark, rope);
        DrawOneBag(sb, rect.X + (rect.Width / 2) + 2, rect.Y + rect.Height / 2 + 1,
                   rect.Width - 4, (rect.Height - 4) / 2 - 1, bag, bagLight, bagDark, rope);

        if (topExposed)
        {
            // Top stripe — a thin extra highlight
            sb.Draw(_pixel, new Rectangle(rect.X, rect.Y, rect.Width, 1), bagLight);
        }
    }

    private void DrawOneBag(SpriteBatch sb, int x, int y, int w, int h, Color bag, Color light, Color dark, Color rope)
    {
        // Main rounded rectangle
        sb.Draw(_pixel, new Rectangle(x, y, w, h), bag);
        sb.Draw(_pixel, new Rectangle(x, y, w, 2), light);
        sb.Draw(_pixel, new Rectangle(x, y + h - 2, w, 2), dark);
        // Knot on right side — tied with rope
        sb.Draw(_pixel, new Rectangle(x + w - 3, y + h / 2 - 1, 2, 3), rope);
        // Cross stitching line
        sb.Draw(_pixel, new Rectangle(x + 2, y + h / 2, w - 4, 1), dark);
    }

    private void DrawCrate(SpriteBatch sb, Rectangle rect)
    {
        var wood = new Color(160, 104, 48);
        var woodLight = new Color(210, 156, 88);
        var woodDark = new Color(102, 60, 24);
        var nail = new Color(70, 60, 40);

        int h = 10;
        sb.Draw(_pixel, new Rectangle(rect.X, rect.Y, rect.Width, h), wood);
        sb.Draw(_pixel, new Rectangle(rect.X, rect.Y, rect.Width, 2), woodLight);
        sb.Draw(_pixel, new Rectangle(rect.X, rect.Y + h - 2, rect.Width, 2), woodDark);
        // Plank seams
        sb.Draw(_pixel, new Rectangle(rect.X + rect.Width / 3, rect.Y, 1, h), woodDark);
        sb.Draw(_pixel, new Rectangle(rect.X + 2 * rect.Width / 3, rect.Y, 1, h), woodDark);
        // Nails
        sb.Draw(_pixel, new Rectangle(rect.X + 4, rect.Y + 3, 2, 2), nail);
        sb.Draw(_pixel, new Rectangle(rect.X + rect.Width - 6, rect.Y + 3, 2, 2), nail);
    }

    private void DrawBarbedWire(SpriteBatch sb, Rectangle rect)
    {
        var post = new Color(58, 52, 44);
        var wire = new Color(140, 140, 130);
        var barb = new Color(180, 180, 170);

        // Wooden posts at each edge
        sb.Draw(_pixel, new Rectangle(rect.X + 2, rect.Bottom - 22, 3, 22), post);
        sb.Draw(_pixel, new Rectangle(rect.Right - 5, rect.Bottom - 22, 3, 22), post);
        // Horizontal wire strands (3 rows, with sagging)
        for (int row = 0; row < 3; row++)
        {
            int yLine = rect.Bottom - 6 - row * 6;
            sb.Draw(_pixel, new Rectangle(rect.X + 4, yLine, rect.Width - 8, 1), wire);
            // Sag
            sb.Draw(_pixel, new Rectangle(rect.X + rect.Width / 2, yLine + 1, 2, 1), wire);
            // Barbs
            for (int bx = rect.X + 6; bx < rect.Right - 4; bx += 6)
            {
                sb.Draw(_pixel, new Rectangle(bx, yLine - 1, 1, 3), barb);
            }
        }
    }
}
