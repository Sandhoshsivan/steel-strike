using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SteelStrike.Graphics;

/// <summary>
/// Draws concentric soft halos around a point to fake a bloom effect. Cheap and readable.
/// Call before you draw the actual sprite so the halo sits behind it.
/// </summary>
public sealed class GlowRenderer
{
    private readonly Texture2D _pixel;

    public GlowRenderer(Texture2D pixel) => _pixel = pixel;

    public void DrawGlow(SpriteBatch sb, Vector2 center, int radius, Color color, int rings = 4)
    {
        for (int i = rings; i >= 1; i--)
        {
            int r = radius * i / rings;
            int alpha = (80 / i);
            DrawFilledCircle(sb, (int)center.X, (int)center.Y, r, new Color(color.R, color.G, color.B, alpha));
        }
        // Bright core
        DrawFilledCircle(sb, (int)center.X, (int)center.Y, radius / 6, new Color(255, 255, 255, 150));
    }

    public void DrawSoftBox(SpriteBatch sb, Rectangle bounds, Color color, int padding = 6)
    {
        // Halo around a rectangular sprite
        for (int i = padding; i >= 1; i--)
        {
            int alpha = 18 - (padding - i) * 3;
            if (alpha <= 0) continue;
            sb.Draw(_pixel, new Rectangle(bounds.X - i, bounds.Y - i, bounds.Width + i * 2, bounds.Height + i * 2),
                new Color(color.R, color.G, color.B, alpha));
        }
    }

    private void DrawFilledCircle(SpriteBatch sb, int cx, int cy, int r, Color c)
    {
        for (int y = -r; y <= r; y++)
        {
            int w = (int)System.MathF.Sqrt(r * r - y * y);
            sb.Draw(_pixel, new Rectangle(cx - w, cy + y, w * 2, 1), c);
        }
    }
}
