using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SteelStrike.Core;

namespace SteelStrike.Graphics;

/// <summary>
/// Metal Slug desert sky: pale blue → sandy horizon, distant dunes, drifting clouds,
/// flags, a solitary watchtower / rusted truck silhouette.
/// </summary>
public sealed class DesertSky
{
    private readonly Texture2D _pixel;
    private readonly (float X, int Y, float Speed)[] _clouds;
    private float _time;

    public DesertSky(Texture2D pixel, int vpW, int vpH)
    {
        _pixel = pixel;
        var rng = new Random(7);
        _clouds = new (float, int, float)[5];
        for (int i = 0; i < _clouds.Length; i++)
            _clouds[i] = ((float)rng.NextDouble() * vpW, 60 + rng.Next(120), 6f + (float)rng.NextDouble() * 10f);
    }

    public void Update(float dt) => _time += dt;

    public void Draw(SpriteBatch sb, Camera2D camera, int vpW, int vpH)
    {
        // Sky gradient — pale blue top → warm sand horizon
        var top = new Color(156, 204, 220);
        var mid = new Color(216, 202, 168);
        var horizon = new Color(238, 218, 170);
        int bands = 30;
        int skyH = vpH * 2 / 3;
        for (int i = 0; i < bands; i++)
        {
            float t = i / (float)(bands - 1);
            var c = t < 0.5f ? Lerp(top, mid, t * 2f) : Lerp(mid, horizon, (t - 0.5f) * 2f);
            sb.Draw(_pixel, new Rectangle(0, i * skyH / bands, vpW, skyH / bands + 1), c);
        }
        // Ground haze
        sb.Draw(_pixel, new Rectangle(0, skyH, vpW, vpH - skyH + 1), new Color(168, 142, 94));

        // Sun
        DrawSun(sb, vpW - 180, 90, 44);

        // Drifting clouds
        foreach (var (x, y, speed) in _clouds)
        {
            float pos = (x + _time * speed) % (vpW + 120);
            if (pos < -80) pos += vpW + 120;
            int cw = 60, ch = 14;
            sb.Draw(_pixel, new Rectangle((int)pos, y, cw, ch), new Color(255, 255, 240, 180));
            sb.Draw(_pixel, new Rectangle((int)pos + 10, y - 4, cw - 20, ch), new Color(255, 255, 240, 200));
            sb.Draw(_pixel, new Rectangle((int)pos, y + ch - 2, cw, 2), new Color(210, 190, 150, 180));
        }

        // Distant mountain / dune silhouettes (parallax)
        DrawDunes(sb, camera, vpW, skyH, new Color(180, 150, 100), 0.12f, baseY: skyH - 30, peakH: 36, spacing: 240);
        DrawDunes(sb, camera, vpW, skyH, new Color(148, 118, 72), 0.22f, baseY: skyH - 10, peakH: 28, spacing: 180);

        // Watchtower silhouette
        DrawWatchtower(sb, camera, vpW, skyH);

        // Rusted vehicle silhouette
        DrawRustyVehicle(sb, camera, vpW, skyH);
    }

    private void DrawSun(SpriteBatch sb, int cx, int cy, int r)
    {
        for (int ring = r + 14; ring >= r; ring -= 2)
        {
            int a = Math.Max(0, 70 - (ring - r) * 4);
            DrawRing(sb, cx, cy, ring, new Color(255, 220, 170, a));
        }
        DrawFilledCircle(sb, cx, cy, r, new Color(255, 235, 180));
        DrawFilledCircle(sb, cx, cy, r / 2, Color.White);
    }

    private void DrawDunes(SpriteBatch sb, Camera2D camera, int vpW, int vpH, Color color, float parallax, int baseY, int peakH, int spacing)
    {
        float scroll = camera.Position.X * parallax;
        int startX = -(int)(scroll % spacing) - spacing;
        for (int px = startX; px < vpW + spacing; px += spacing)
        {
            int cx = px + spacing / 2;
            for (int h = 0; h < peakH; h++)
            {
                int w = spacing - (h * spacing / peakH);
                sb.Draw(_pixel, new Rectangle(cx - w / 2, baseY - h, w, 2), color);
            }
        }
    }

    private void DrawWatchtower(SpriteBatch sb, Camera2D camera, int vpW, int skyH)
    {
        int baseX = (int)(-camera.Position.X * 0.3f + 280) % (vpW * 2);
        if (baseX < -80) baseX += vpW * 2;
        int y = skyH - 80;
        var wood = new Color(72, 52, 28);
        // Legs (X-shape)
        for (int i = 0; i < 70; i++)
        {
            sb.Draw(_pixel, new Rectangle(baseX - 12 + i / 4, y + i, 2, 1), wood);
            sb.Draw(_pixel, new Rectangle(baseX + 10 - i / 4, y + i, 2, 1), wood);
        }
        // Platform
        sb.Draw(_pixel, new Rectangle(baseX - 14, y - 2, 30, 4), wood);
        // Roof
        for (int i = 0; i < 14; i++)
            sb.Draw(_pixel, new Rectangle(baseX - 14 + i, y - 4 - i, 30 - i * 2, 1), new Color(108, 76, 40));
        // Flag
        sb.Draw(_pixel, new Rectangle(baseX, y - 22, 1, 20), wood);
        sb.Draw(_pixel, new Rectangle(baseX + 1, y - 22, 12, 8), new Color(180, 50, 50));
    }

    private void DrawRustyVehicle(SpriteBatch sb, Camera2D camera, int vpW, int skyH)
    {
        int baseX = (int)(-camera.Position.X * 0.4f + 900) % (vpW * 2);
        if (baseX < -120) baseX += vpW * 2;
        int y = skyH - 22;
        var rust = new Color(128, 72, 48);
        var rustDark = new Color(80, 44, 28);
        sb.Draw(_pixel, new Rectangle(baseX, y, 60, 18), rust);
        sb.Draw(_pixel, new Rectangle(baseX, y + 16, 60, 2), rustDark);
        sb.Draw(_pixel, new Rectangle(baseX + 10, y - 10, 30, 12), rust);
        sb.Draw(_pixel, new Rectangle(baseX + 12, y - 8, 6, 6), new Color(40, 50, 60));   // window
        // Wheels
        sb.Draw(_pixel, new Rectangle(baseX + 4, y + 14, 10, 10), new Color(30, 28, 24));
        sb.Draw(_pixel, new Rectangle(baseX + 46, y + 14, 10, 10), new Color(30, 28, 24));
    }

    private void DrawRing(SpriteBatch sb, int cx, int cy, int r, Color c)
    {
        for (int a = 0; a < 360; a += 6)
        {
            int x = cx + (int)(Math.Cos(a * Math.PI / 180) * r);
            int y = cy + (int)(Math.Sin(a * Math.PI / 180) * r);
            sb.Draw(_pixel, new Rectangle(x, y, 2, 2), c);
        }
    }

    private void DrawFilledCircle(SpriteBatch sb, int cx, int cy, int r, Color c)
    {
        for (int y = -r; y <= r; y++)
        {
            int w = (int)Math.Sqrt(r * r - y * y);
            sb.Draw(_pixel, new Rectangle(cx - w, cy + y, w * 2, 1), c);
        }
    }

    private static Color Lerp(Color a, Color b, float t)
    {
        t = MathHelper.Clamp(t, 0f, 1f);
        return new Color(
            (int)(a.R + (b.R - a.R) * t),
            (int)(a.G + (b.G - a.G) * t),
            (int)(a.B + (b.B - a.B) * t));
    }
}
