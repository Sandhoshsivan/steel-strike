using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SteelStrike.Levels;

namespace SteelStrike.Graphics;

/// <summary>
/// Tile renderer backed by the real Sunny Land tileset PNG. Sub-region coordinates
/// were verified by inspecting tileset.png visually.
/// </summary>
public sealed class SunnyLandTileRenderer
{
    private readonly Texture2D _tileset;
    private readonly Texture2D _pixel;

    // Verified regions in the Sunny Land tileset (16x16 per tile).
    private static readonly Rectangle SrcGrassTop = new(16, 0, 16, 16);
    private static readonly Rectangle SrcDirt     = new(16, 16, 16, 16);
    // Wooden bridge plank — top strip of the bridge tile (horizontal planks around col 3, row 1).
    private static readonly Rectangle SrcPlank    = new(48, 16, 16, 8);

    public SunnyLandTileRenderer(AssetLoader assets, Texture2D pixel)
    {
        _tileset = assets.Require("sunny-land/Sunny-land-files/Assets/environment/tileset.png");
        _pixel = pixel;
    }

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
            var dest = new Rectangle(tx * ts, ty * ts, ts, ts);
            switch (k)
            {
                case TileKind.Solid:
                    bool topExposed = !grid.IsSolid(tx, ty - 1) && grid.Get(tx, ty - 1) != TileKind.OneWay;
                    var src = topExposed ? SrcGrassTop : SrcDirt;
                    sb.Draw(_tileset, dest, src, Color.White);
                    break;
                case TileKind.OneWay:
                    // Plank sits at the top 8 world px of the cell, scaled ×2 from 8-tall source.
                    sb.Draw(_tileset, new Rectangle(dest.X, dest.Y, dest.Width, dest.Height / 2), SrcPlank, Color.White);
                    break;
                case TileKind.Spike:
                    DrawProceduralSpike(sb, dest);
                    break;
            }
        }
    }

    /// <summary>
    /// Sunny Land's tileset has no dedicated spike sprite, so we draw spikes
    /// procedurally (three metallic triangles on a flat base). No tileset sample
    /// means no unconditional red contamination band like the previous version.
    /// </summary>
    private void DrawProceduralSpike(SpriteBatch sb, Rectangle dest)
    {
        var baseDark = new Color(50, 44, 34);
        var shaft = new Color(130, 120, 100);
        var tip = new Color(210, 200, 170);

        // Base strip
        sb.Draw(_pixel, new Rectangle(dest.X, dest.Bottom - 5, dest.Width, 5), baseDark);
        sb.Draw(_pixel, new Rectangle(dest.X, dest.Bottom - 5, dest.Width, 1), shaft);

        int sp = dest.Width / 3;
        int baseY = dest.Bottom - 5;
        for (int i = 0; i < 3; i++)
        {
            int cx = dest.X + sp * i + sp / 2;
            for (int h = 0; h < 14; h++)
            {
                int w = Math.Max(1, 5 - h / 3);
                var c = h < 2 ? tip : shaft;
                sb.Draw(_pixel, new Rectangle(cx - w / 2, baseY - h, w, 1), c);
            }
        }
    }
}
