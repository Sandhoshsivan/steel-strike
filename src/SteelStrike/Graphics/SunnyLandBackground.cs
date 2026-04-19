using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SteelStrike.Core;

namespace SteelStrike.Graphics;

/// <summary>
/// Parallax background using Sunny Land's back/middle/props PNGs.
/// Each layer scrolls at a different rate and is tiled horizontally.
/// A sky-colour clear fills the area above the layers so the viewport never
/// shows the bare framebuffer colour.
/// </summary>
public sealed class SunnyLandBackground
{
    private readonly Texture2D _back;
    private readonly Texture2D _middle;
    private readonly Texture2D _props;
    private readonly Texture2D _pixel;

    public SunnyLandBackground(AssetLoader assets, Texture2D pixel)
    {
        const string root = "sunny-land/Sunny-land-files/Assets/environment/Background";
        _back = assets.Require(root + "/back.png");
        _middle = assets.Require(root + "/middle.png");
        _props = assets.Require(root + "/props.png");
        _pixel = pixel;
    }

    public void Draw(SpriteBatch sb, Camera2D camera, int viewportW, int viewportH)
    {
        const int scale = 2;

        // 1. Sky gradient — sampled from back.png top pixels to match the art style.
        //    Paint across the full screen first so layers blend naturally.
        DrawSkyGradient(sb, viewportW, viewportH);

        // 2. Parallax layers, bottom-anchored so horizon lines up with world ground.
        //    Parallax factors compensate for camera zoom so feel is consistent.
        float z = camera.Zoom;
        DrawLayer(sb, _back, camera, viewportW, viewportH, parallax: 0.15f * z, scale: scale);
        DrawLayer(sb, _middle, camera, viewportW, viewportH, parallax: 0.30f * z, scale: scale);
        DrawLayer(sb, _props, camera, viewportW, viewportH, parallax: 0.55f * z, scale: scale);
    }

    private void DrawSkyGradient(SpriteBatch sb, int vpW, int vpH)
    {
        var top = new Color(48, 74, 108);
        var mid = new Color(92, 130, 168);
        var horizon = new Color(150, 180, 200);
        int bands = 24;
        int h = vpH / bands + 1;
        for (int i = 0; i < bands; i++)
        {
            float t = i / (float)(bands - 1);
            var c = t < 0.5f ? Lerp(top, mid, t * 2f) : Lerp(mid, horizon, (t - 0.5f) * 2f);
            sb.Draw(_pixel, new Rectangle(0, i * h, vpW, h), c);
        }
    }

    private void DrawLayer(SpriteBatch sb, Texture2D tex, Camera2D camera, int vpW, int vpH, float parallax, int scale)
    {
        int drawW = tex.Width * scale;
        int drawH = tex.Height * scale;
        int y = vpH - drawH;

        // If layer is taller than viewport (e.g. middle.png 368×2=736 vs vpH=720),
        // crop from the TOP of the source so we don't lose the horizon detail.
        Rectangle? src = null;
        if (drawH > vpH)
        {
            int extraWorld = drawH - vpH;
            int extraSrc = extraWorld / scale;
            src = new Rectangle(0, extraSrc, tex.Width, tex.Height - extraSrc);
            drawH = vpH;
            y = 0;
        }

        float scroll = camera.Position.X * parallax;
        int offset = -(int)(scroll % drawW);
        for (int x = offset - drawW; x < vpW + drawW; x += drawW)
        {
            sb.Draw(tex, new Rectangle(x, y, drawW, drawH), src, Color.White);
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
