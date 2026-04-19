using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SteelStrike.Entities;

namespace SteelStrike.Graphics;

/// <summary>
/// Hand-authored pixel-art soldier sprites in Metal Slug style. Each frame is a 12x20
/// string grid rendered at 3x scale (final: 36x60 on screen). Proper black outlines,
/// multi-tone shading per material, distinct pose frames.
/// </summary>
public sealed class AuthoredSoldierSprite
{
    private readonly Texture2D _pixel;
    private readonly PixelArtSprite _idle;
    private readonly PixelArtSprite _runA;
    private readonly PixelArtSprite _runB;
    private readonly PixelArtSprite _jump;
    private readonly PixelArtSprite _crouch;
    private readonly PixelArtSprite _aimUp;

    public const int Scale = 3;

    public AuthoredSoldierSprite(Texture2D pixel)
    {
        _pixel = pixel;

        var palette = new Dictionary<char, Color>
        {
            ['X'] = new Color(20, 18, 24),          // outline black
            ['R'] = new Color(210, 50, 56),         // beret red
            ['r'] = new Color(148, 28, 40),         // beret shadow
            ['S'] = new Color(250, 212, 172),       // skin
            ['s'] = new Color(210, 164, 126),       // skin shadow
            ['H'] = new Color(255, 232, 196),       // skin highlight
            ['W'] = new Color(255, 255, 255),       // eye white
            ['G'] = new Color(108, 128, 72),        // olive mid
            ['g'] = new Color(62, 76, 40),          // olive dark
            ['L'] = new Color(148, 170, 100),       // olive light / strap highlight
            ['T'] = new Color(182, 148, 96),        // pants tan
            ['t'] = new Color(130, 98, 60),         // pants dark
            ['K'] = new Color(52, 34, 24),          // boot
            ['k'] = new Color(28, 18, 12),          // boot shadow
            ['M'] = new Color(56, 60, 72),          // rifle metal
            ['m'] = new Color(92, 60, 34),          // rifle wood
            ['B'] = new Color(76, 54, 32),          // belt
            ['b'] = new Color(48, 30, 18),          // belt shadow
        };

        // IDLE (facing right, rifle held forward)
        _idle = new PixelArtSprite(new[]
        {
            "............",
            "....XXXX....",
            "...XRRRRRX..",
            "..XRRRRRRRX.",
            "..XrrRRRRRX.",
            "...XSSSSSX..",
            "...XsWXWsX..",
            "...XsSSSSX..",
            "....XSSSX...",
            "..XXGGGGXX..",
            ".XGGLGGGGX..",
            ".XGLGGGGGMM.",
            ".XGGGGGGGMMm",
            ".XGgggGGGGX.",
            "..XBBBBBBX..",
            "..XTTXTTTX..",
            "..XtTXTttX..",
            "..XTTXTTTX..",
            ".XKKXXXKKKX.",
            ".XkKXXXKkkX.",
        }, palette, anchorX: 6, anchorY: 19);

        // RUN frame A (legs split, arms swinging)
        _runA = new PixelArtSprite(new[]
        {
            "............",
            "....XXXX....",
            "...XRRRRRX..",
            "..XRRRRRRRX.",
            "..XrrRRRRRX.",
            "...XSSSSSX..",
            "...XsWXWsX..",
            "...XsSSSSX..",
            "....XSSSX...",
            "..XXGGGGXX..",
            ".XGGLGGGGX..",
            ".XGLGGGGGMM.",
            ".XGGGGGGGMMm",
            ".XGgggGGGGX.",
            "..XBBBBBBX..",
            "..XTTTXTTX..",
            "..XttTXTtX..",
            ".XTTTX.XTTX.",
            ".XKKKX..XKK.",
            ".XkkkX..XkK.",
        }, palette, anchorX: 6, anchorY: 19);

        // RUN frame B (legs crossed / back leg forward)
        _runB = new PixelArtSprite(new[]
        {
            "............",
            "....XXXX....",
            "...XRRRRRX..",
            "..XRRRRRRRX.",
            "..XrrRRRRRX.",
            "...XSSSSSX..",
            "...XsWXWsX..",
            "...XsSSSSX..",
            "....XSSSX...",
            "..XXGGGGXX..",
            ".XGGLGGGGX..",
            ".XGLGGGGGMM.",
            ".XGGGGGGGMMm",
            ".XGgggGGGGX.",
            "..XBBBBBBX..",
            "..XTXTTTTX..",
            "..XTXTttTX..",
            ".XTX.XTTTX..",
            ".XKX..XKKX..",
            ".XkX..XKkX..",
        }, palette, anchorX: 6, anchorY: 19);

        // JUMP (knees up, rifle tucked)
        _jump = new PixelArtSprite(new[]
        {
            "............",
            "....XXXX....",
            "...XRRRRRX..",
            "..XRRRRRRRX.",
            "..XrrRRRRRX.",
            "...XSSSSSX..",
            "...XsWXWsX..",
            "...XsSSSSX..",
            "....XSSSX...",
            "..XXGGGGXXX.",
            ".XGGLGGGGMMM",
            ".XGLGGGGGMMm",
            ".XGGGGGGGGX.",
            "..XBBBBBBX..",
            "..XTTTTTX...",
            ".XTTTTTTTX..",
            ".XTtTTTttX..",
            ".XXKKKKKKXX.",
            ".XKkkkkkkKX.",
            "..XXXXXXXX..",
        }, palette, anchorX: 6, anchorY: 19);

        // CROUCH
        _crouch = new PixelArtSprite(new[]
        {
            "............",
            "............",
            "............",
            "............",
            "....XXXX....",
            "...XRRRRRX..",
            "..XRRRRRRRX.",
            "..XrrRRRRRX.",
            "...XSSSSSX..",
            "...XsWXWsX..",
            "...XsSSSSX..",
            "..XXGGGGXX..",
            ".XGGLGGGGMMM",
            ".XGLGGGGGMMm",
            ".XGGgggGGGX.",
            ".XBBBBBBBX..",
            "..XTTTTTTX..",
            ".XXKKKKKKX..",
            ".XKkkkkkkX..",
            "..XXXXXXXX..",
        }, palette, anchorX: 6, anchorY: 19);

        // AIM UP (rifle pointing up)
        _aimUp = new PixelArtSprite(new[]
        {
            "........MM..",
            "........MMm.",
            "........MMm.",
            "........MMm.",
            "....XXXXMMm.",
            "...XRRRRXMm.",
            "..XRRRRRXXX.",
            "..XrrRRRRRX.",
            "...XSSSSSX..",
            "...XsWXWsX..",
            "...XsSSSSX..",
            "..XXGGGGXX..",
            ".XGGLGGGGX..",
            ".XGLGGGGGX..",
            ".XGGgggGGX..",
            "..XBBBBBBX..",
            "..XTTXTTTX..",
            "..XTTXTTTX..",
            ".XKKXXXKKKX.",
            ".XkKXXXKkkX.",
        }, palette, anchorX: 6, anchorY: 19);
    }

    public void Draw(SpriteBatch sb, Soldier hero, float totalSeconds, bool firedThisFrame)
    {
        int px = (int)hero.Position.X;
        int py = (int)hero.Position.Y;
        int dir = hero.Facing >= 0 ? 1 : -1;
        bool flip = dir < 0;

        if (hero.IsInvulnerable && ((int)(totalSeconds * 20f) & 1) == 0) return;

        PixelArtSprite frame;
        bool aimUp = hero.AimY < -0.4f;
        bool airborne = hero.State == SoldierState.Jump || hero.State == SoldierState.Fall;
        bool crouching = hero.IsCrouching;
        bool running = hero.State == SoldierState.Run;

        if (crouching) frame = _crouch;
        else if (aimUp && !airborne) frame = _aimUp;
        else if (airborne) frame = _jump;
        else if (running) frame = ((int)(totalSeconds * 12f) & 1) == 0 ? _runA : _runB;
        else frame = _idle;

        frame.Draw(sb, _pixel, px, py, Scale, flip);

        // Muzzle flash overlay
        if (firedThisFrame)
        {
            int dx = flip ? -1 : 1;
            if (aimUp && !airborne)
            {
                int fx = px + dx * 3 * Scale;
                int fy = py - 20 * Scale;
                DrawMuzzle(sb, fx, fy);
            }
            else
            {
                int fx = px + dx * 6 * Scale;
                int fy = py - 9 * Scale;
                DrawMuzzle(sb, fx, fy);
            }
        }
    }

    private void DrawMuzzle(SpriteBatch sb, int cx, int cy)
    {
        sb.Draw(_pixel, new Rectangle(cx - 6, cy - 2, 12, 4), new Color(255, 220, 110));
        sb.Draw(_pixel, new Rectangle(cx - 4, cy - 4, 8, 8), new Color(255, 240, 160, 200));
        sb.Draw(_pixel, new Rectangle(cx - 2, cy - 2, 4, 4), Color.White);
    }
}
