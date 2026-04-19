using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SteelStrike.Entities;

namespace SteelStrike.Graphics;

/// <summary>
/// Metal Slug-style procedural soldier. 24x32 equivalent. Red beret, olive tunic,
/// tan pants, big brown boots. 4-frame run cycle. Crouch pose. Aim-up pose.
/// </summary>
public sealed class SoldierSprite
{
    private readonly Texture2D _pixel;
    private readonly Color _beret       = new(192, 36, 44);
    private readonly Color _beretDark   = new(130, 20, 28);
    private readonly Color _skin        = new(252, 212, 172);
    private readonly Color _skinShadow  = new(200, 148, 112);
    private readonly Color _tunic       = new(96, 108, 64);       // olive drab
    private readonly Color _tunicLight  = new(138, 150, 92);
    private readonly Color _tunicDark   = new(56, 66, 36);
    private readonly Color _pants       = new(172, 140, 88);      // tan
    private readonly Color _pantsDark   = new(118, 92, 56);
    private readonly Color _boots       = new(44, 28, 18);
    private readonly Color _bootsLight  = new(84, 56, 36);
    private readonly Color _rifle       = new(40, 36, 32);
    private readonly Color _rifleWood   = new(100, 60, 36);
    private readonly Color _muzzle      = new(255, 220, 110);

    public SoldierSprite(Texture2D pixel) => _pixel = pixel;

    public void Draw(SpriteBatch sb, Soldier hero, float totalSeconds, bool firedThisFrame)
    {
        int px = (int)hero.Position.X;
        int py = (int)hero.Position.Y;
        int dir = hero.Facing >= 0 ? 1 : -1;

        // I-frame flicker
        if (hero.IsInvulnerable && ((int)(totalSeconds * 20f) & 1) == 0) return;

        bool running = hero.State == SoldierState.Run;
        bool crouching = hero.IsCrouching;
        bool airborne = hero.State == SoldierState.Jump || hero.State == SoldierState.Fall;
        int runFrame = (int)(totalSeconds * 12f) & 3;
        bool aimUp = hero.AimY < -0.4f;

        int yFeet = py;

        if (crouching)
        {
            DrawCrouched(sb, px, yFeet, dir, firedThisFrame);
            return;
        }

        // Legs
        DrawLegs(sb, px, yFeet, dir, running, runFrame, airborne);
        // Torso
        DrawTorso(sb, px, yFeet, dir);
        // Head
        DrawHead(sb, px, yFeet, dir, aimUp);
        // Rifle
        DrawRifle(sb, px, yFeet, dir, aimUp, firedThisFrame);
    }

    private void DrawLegs(SpriteBatch sb, int px, int py, int dir, bool running, int frame, bool airborne)
    {
        int leftLegX = px - 5, rightLegX = px + 1;
        int leftH = 10, rightH = 10;
        int leftOff = 0, rightOff = 0;

        if (airborne)
        {
            // Jump pose — knees up, rearmost leg trailing
            leftH = 7; rightH = 9;
            leftOff = -1 * dir; rightOff = 1 * dir;
        }
        else if (running)
        {
            switch (frame)
            {
                case 0: leftOff = -2; rightOff = 2; leftH = 9; rightH = 11; break;
                case 1: leftOff = 0; rightOff = 0; leftH = 10; rightH = 10; break;
                case 2: leftOff = 2; rightOff = -2; leftH = 11; rightH = 9; break;
                case 3: leftOff = 0; rightOff = 0; leftH = 10; rightH = 10; break;
            }
        }
        // Pants
        R(sb, leftLegX + leftOff, py - leftH, 4, leftH, _pants);
        R(sb, rightLegX + rightOff, py - rightH, 4, rightH, _pants);
        // Pants shading
        R(sb, leftLegX + leftOff + 3, py - leftH, 1, leftH, _pantsDark);
        R(sb, rightLegX + rightOff + 3, py - rightH, 1, rightH, _pantsDark);
        // Boots
        R(sb, leftLegX + leftOff - 1, py - 2, 6, 3, _boots);
        R(sb, rightLegX + rightOff - 1, py - 2, 6, 3, _boots);
        R(sb, leftLegX + leftOff - 1, py - 2, 6, 1, _bootsLight);
        R(sb, rightLegX + rightOff - 1, py - 2, 6, 1, _bootsLight);
    }

    private void DrawTorso(SpriteBatch sb, int px, int py, int dir)
    {
        // Olive tunic + bandolier across chest
        R(sb, px - 7, py - 22, 14, 12, _tunic);
        R(sb, px - 7, py - 22, 14, 1, _tunicLight);
        R(sb, px - 7, py - 11, 14, 1, _tunicDark);
        // Diagonal bandolier (strap of bullets across chest)
        var strap = new Color(100, 72, 40);
        var strapDot = new Color(220, 180, 90);
        for (int i = 0; i < 10; i++)
        {
            int sy = py - 22 + i;
            int sx = px - 5 + (dir > 0 ? i : (9 - i));
            R(sb, sx, sy, 2, 1, strap);
            if (i % 3 == 0) R(sb, sx, sy, 1, 1, strapDot);
        }
        // Belt
        R(sb, px - 7, py - 11, 14, 2, new Color(60, 44, 30));
        R(sb, px - 1, py - 11, 2, 2, new Color(200, 170, 80));   // buckle
    }

    private void DrawHead(SpriteBatch sb, int px, int py, int dir, bool aimUp)
    {
        int hy = py - 30;
        // Face
        R(sb, px - 4, hy + 2, 8, 6, _skin);
        R(sb, px - 4, hy + 7, 8, 1, _skinShadow);
        // Beret (classic red, slanted)
        R(sb, px - 5, hy, 10, 3, _beret);
        R(sb, px + (dir > 0 ? 4 : -5), hy - 1, 1, 3, _beret);   // beret peak on facing side
        R(sb, px - 5, hy + 2, 10, 1, _beretDark);
        // Eye
        int eyeX = dir > 0 ? px + 2 : px - 2;
        R(sb, eyeX - (dir > 0 ? 0 : 0), hy + 4, 1, 2, Color.Black);
        // Eyebrow
        R(sb, eyeX - 1, hy + 3, 3, 1, new Color(60, 40, 30));
        // Jaw/chin
        R(sb, px - 3, hy + 8, 6, 2, _skin);
    }

    private void DrawRifle(SpriteBatch sb, int px, int py, int dir, bool aimUp, bool firing)
    {
        if (aimUp)
        {
            // Rifle pointing up
            int rx = px + dir * 4;
            R(sb, rx - 2, py - 38, 3, 10, _rifle);
            R(sb, rx - 1, py - 40, 2, 4, _rifleWood);
            if (firing) { R(sb, rx - 3, py - 44, 5, 4, _muzzle); R(sb, rx - 1, py - 44, 1, 2, Color.White); }
        }
        else
        {
            // Rifle pointing forward (arm outstretched)
            int shoulderY = py - 20;
            int startX = dir > 0 ? px + 6 : px - 6;
            // Wooden stock
            R(sb, startX + (dir > 0 ? -3 : 0), shoulderY + 1, 4, 3, _rifleWood);
            // Main body
            R(sb, startX, shoulderY, 12 * dir, 3, _rifle);
            // Sight
            R(sb, startX + dir * 3, shoulderY - 1, 2, 1, _rifle);
            // Barrel
            R(sb, startX + dir * 10, shoulderY + 1, 3, 1, _rifle);
            // Arm holding it
            R(sb, startX + (dir > 0 ? -1 : -1), shoulderY + 1, 3, 3, _skin);
            if (firing)
            {
                int mx = startX + dir * 13;
                R(sb, mx, shoulderY - 1, 5 * dir, 4, _muzzle);
                R(sb, mx + dir, shoulderY, 3 * dir, 2, new Color(255, 255, 200));
                R(sb, mx + dir * 2, shoulderY, 1, 1, Color.White);
            }
        }
    }

    private void DrawCrouched(SpriteBatch sb, int px, int py, int dir, bool firing)
    {
        // Compressed pose — feet on ground, knees bent
        // Legs
        R(sb, px - 6, py - 5, 4, 5, _pants);
        R(sb, px + 2, py - 5, 4, 5, _pants);
        R(sb, px - 7, py - 2, 6, 3, _boots);
        R(sb, px + 1, py - 2, 6, 3, _boots);
        // Torso (shorter)
        R(sb, px - 7, py - 15, 14, 10, _tunic);
        R(sb, px - 7, py - 15, 14, 1, _tunicLight);
        // Head (closer to body)
        int hy = py - 23;
        R(sb, px - 4, hy + 2, 8, 5, _skin);
        R(sb, px - 5, hy, 10, 3, _beret);
        R(sb, px - 5, hy + 2, 10, 1, _beretDark);
        // Rifle forward-low
        int startX = dir > 0 ? px + 6 : px - 6;
        R(sb, startX, py - 13, 10 * dir, 3, _rifle);
        R(sb, startX + (dir > 0 ? -3 : 0), py - 12, 4, 3, _rifleWood);
        R(sb, startX + (dir > 0 ? -1 : -1), py - 11, 3, 2, _skin);
        if (firing)
        {
            int mx = startX + dir * 11;
            R(sb, mx, py - 14, 5 * dir, 4, new Color(255, 220, 110));
            R(sb, mx + dir, py - 13, 2, 2, Color.White);
        }
    }

    private void R(SpriteBatch sb, int x, int y, int w, int h, Color c)
    {
        if (w < 0) { x += w; w = -w; }
        if (h < 0) { y += h; h = -h; }
        sb.Draw(_pixel, new Rectangle(x, y, w, h), c);
    }
}
