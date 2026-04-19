using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SteelStrike.Graphics;

/// <summary>
/// CRT TV / arcade cabinet feel: horizontal scanlines, phosphor RGB mask,
/// slight chromatic aberration, barrel-vignette corners. Applied as a full-screen overlay.
/// </summary>
public sealed class CrtOverlay
{
    private readonly Texture2D _pixel;

    public CrtOverlay(Texture2D pixel) => _pixel = pixel;

    public void Draw(SpriteBatch sb, int viewportW, int viewportH)
    {
        // 1. Horizontal scanlines — dim row every 3 pixels (good mix of retro + legibility)
        var scanColor = new Color(0, 0, 0, 60);
        for (int y = 0; y < viewportH; y += 3)
        {
            sb.Draw(_pixel, new Rectangle(0, y, viewportW, 1), scanColor);
        }

        // 2. Phosphor RGB mask — faint vertical RGB stripes, very subtle
        //    (cycles R→G→B every 3 columns; lighter on the column center)
        var maskColors = new[] {
            new Color(255, 40, 40, 14),
            new Color(40, 255, 40, 14),
            new Color(40, 40, 255, 14),
        };
        for (int x = 0; x < viewportW; x++)
        {
            sb.Draw(_pixel, new Rectangle(x, 0, 1, viewportH), maskColors[x % 3]);
        }

        // 3. Corner barrel-darkening (fake curvature) — four triangular gradients
        DrawCornerDarkening(sb, viewportW, viewportH);

        // 4. Soft outer glow / phosphor bleed at edges
        for (int i = 0; i < 24; i++)
        {
            int a = 80 - i * 3;
            if (a < 0) a = 0;
            sb.Draw(_pixel, new Rectangle(0, i, viewportW, 1), new Color(0, 0, 0, a));
            sb.Draw(_pixel, new Rectangle(0, viewportH - 1 - i, viewportW, 1), new Color(0, 0, 0, a));
            sb.Draw(_pixel, new Rectangle(i, 0, 1, viewportH), new Color(0, 0, 0, a));
            sb.Draw(_pixel, new Rectangle(viewportW - 1 - i, 0, 1, viewportH), new Color(0, 0, 0, a));
        }

        // 5. Tiny brightness flicker band travelling vertically — subtle "rolling" artifact
        int rollY = (int)((System.DateTime.Now.TimeOfDay.TotalSeconds * 120f) % (viewportH + 60)) - 30;
        for (int i = 0; i < 24; i++)
        {
            sb.Draw(_pixel, new Rectangle(0, rollY + i, viewportW, 1), new Color(255, 255, 255, 4));
        }
    }

    private void DrawCornerDarkening(SpriteBatch sb, int vpW, int vpH)
    {
        // Four corner diagonals: fake barrel curvature.
        int cornerSize = System.Math.Min(vpW, vpH) / 4;
        for (int i = 0; i < cornerSize; i++)
        {
            int alpha = (cornerSize - i) * 180 / cornerSize;
            alpha = alpha * alpha / 180;
            if (alpha <= 0) continue;
            var c = new Color(0, 0, 0, alpha);
            sb.Draw(_pixel, new Rectangle(i, i, 1, 1), c);                              // TL
            sb.Draw(_pixel, new Rectangle(vpW - 1 - i, i, 1, 1), c);                    // TR
            sb.Draw(_pixel, new Rectangle(i, vpH - 1 - i, 1, 1), c);                    // BL
            sb.Draw(_pixel, new Rectangle(vpW - 1 - i, vpH - 1 - i, 1, 1), c);          // BR
        }
    }
}
