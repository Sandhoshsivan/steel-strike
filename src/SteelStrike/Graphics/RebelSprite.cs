using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SteelStrike.Entities;

namespace SteelStrike.Graphics;

/// <summary>Metal Slug-style rebel grunt sprites. Khaki uniform, sunglasses, big boots.</summary>
public sealed class RebelSprite
{
    private readonly Texture2D _pixel;
    private readonly Color _skin      = new(240, 196, 152);
    private readonly Color _uniform   = new(148, 120, 84);    // khaki
    private readonly Color _uniformDk = new(96, 76, 52);
    private readonly Color _pants     = new(118, 98, 66);
    private readonly Color _boots     = new(40, 30, 20);
    private readonly Color _hat       = new(60, 56, 44);      // peaked cap
    private readonly Color _hatDark   = new(36, 32, 24);
    private readonly Color _glasses   = new(30, 30, 30);
    private readonly Color _rifle     = new(40, 36, 32);
    private readonly Color _rifleWd   = new(80, 50, 28);

    public RebelSprite(Texture2D pixel) => _pixel = pixel;

    public void DrawGrunt(SpriteBatch sb, RebelEnemy e, float t)
    {
        if (!e.Alive) return;
        int px = (int)e.Position.X;
        int py = (int)e.Position.Y;
        int dir = e.Facing >= 0 ? 1 : -1;
        int frame = (int)(t * 8f) & 1;

        // Legs
        int legY = py - 10;
        R(sb, px - 5 + (frame == 0 ? -1 : 1), legY, 4, 10, _pants);
        R(sb, px + 1 + (frame == 0 ? 1 : -1), legY, 4, 10, _pants);
        // Boots
        R(sb, px - 6, py - 2, 5, 3, _boots);
        R(sb, px + 1, py - 2, 5, 3, _boots);
        // Uniform
        R(sb, px - 6, py - 20, 12, 10, _uniform);
        R(sb, px - 6, py - 20, 12, 1, _uniformDk);
        R(sb, px - 6, py - 11, 12, 1, _uniformDk);
        // Head
        R(sb, px - 4, py - 26, 8, 6, _skin);
        // Hat (peaked)
        R(sb, px - 5, py - 28, 10, 3, _hat);
        R(sb, px + (dir > 0 ? 4 : -5), py - 26, 1, 2, _hat);  // peak
        R(sb, px - 5, py - 26, 10, 1, _hatDark);
        // Sunglasses
        R(sb, px - 3, py - 23, 6, 2, _glasses);
        // Rifle pointing forward
        int shoulder = py - 18;
        int startX = dir > 0 ? px + 5 : px - 5;
        R(sb, startX, shoulder, 9 * dir, 2, _rifle);
        R(sb, startX + (dir > 0 ? -2 : 0), shoulder, 3, 3, _rifleWd);
    }

    public void DrawProne(SpriteBatch sb, RebelEnemy e, float t)
    {
        if (!e.Alive) return;
        int px = (int)e.Position.X;
        int py = (int)e.Position.Y;
        int dir = e.Facing >= 0 ? 1 : -1;

        // Prone body (low, wide)
        R(sb, px - 10, py - 8, 20, 6, _uniform);
        R(sb, px - 10, py - 8, 20, 1, _uniformDk);
        R(sb, px - 10, py - 3, 20, 1, _uniformDk);
        // Head sticking out
        R(sb, px + dir * 8 - 2, py - 10, 5, 5, _skin);
        R(sb, px + dir * 8 - 2, py - 11, 5, 2, _hat);
        R(sb, px + dir * 8 - 1, py - 8, 3, 1, _glasses);
        // Rifle stretched forward
        R(sb, px + dir * 12, py - 7, 14 * dir, 2, _rifle);
        // Boots sticking out back
        R(sb, px + -dir * 8, py - 2, 4, 2, _boots);
    }

    private void R(SpriteBatch sb, int x, int y, int w, int h, Color c)
    {
        if (w < 0) { x += w; w = -w; }
        sb.Draw(_pixel, new Rectangle(x, y, w, h), c);
    }
}

/// <summary>Big rebel tank sprite — 96x60 footprint with turret + cannon + treads.</summary>
public sealed class TankSprite
{
    private readonly Texture2D _pixel;

    public TankSprite(Texture2D pixel) => _pixel = pixel;

    public void Draw(SpriteBatch sb, RebelEnemy tank, float t)
    {
        if (!tank.Alive) return;
        int px = (int)tank.Position.X;
        int py = (int)tank.Position.Y;
        int dir = tank.Facing >= 0 ? 1 : -1;

        var armor = new Color(110, 96, 62);
        var armorLight = new Color(160, 140, 96);
        var armorDark = new Color(70, 58, 40);
        var tread = new Color(30, 28, 24);
        var treadLight = new Color(80, 76, 68);
        var turret = new Color(100, 88, 56);
        var cannon = new Color(46, 42, 38);
        var detail = new Color(180, 160, 100);

        // Treads (animate)
        int treadFrame = ((int)(t * 16f)) % 6;
        R(sb, px - 48, py - 10, 96, 10, tread);
        for (int i = 0; i < 10; i++)
        {
            int wx = px - 46 + ((i * 10 + treadFrame * dir) % 92);
            R(sb, wx, py - 9, 6, 2, treadLight);
            R(sb, wx, py - 4, 6, 2, treadLight);
        }
        // Wheels
        for (int i = 0; i < 6; i++)
        {
            int wx = px - 40 + i * 16;
            R(sb, wx - 4, py - 8, 8, 8, new Color(60, 54, 40));
            R(sb, wx - 2, py - 6, 4, 4, new Color(120, 108, 74));
        }
        // Hull
        R(sb, px - 44, py - 32, 88, 22, armor);
        R(sb, px - 44, py - 32, 88, 3, armorLight);
        R(sb, px - 44, py - 12, 88, 2, armorDark);
        // Hull slope toward front
        R(sb, px + dir * 44 - (dir > 0 ? 0 : 6), py - 28, 6 * dir, 18, armor);
        R(sb, px + dir * 44, py - 28, 3 * dir, 18, armorLight);
        // Side rivets
        for (int i = -40; i <= 40; i += 12)
        {
            R(sb, px + i, py - 16, 2, 2, detail);
        }
        // Turret
        R(sb, px - 20, py - 48, 40, 18, turret);
        R(sb, px - 20, py - 48, 40, 3, armorLight);
        R(sb, px - 20, py - 33, 40, 3, armorDark);
        // Turret rivets
        R(sb, px - 18, py - 46, 2, 2, detail);
        R(sb, px + 16, py - 46, 2, 2, detail);
        // Cannon
        R(sb, px + (dir > 0 ? 14 : -44), py - 44, 30 * dir, 5, cannon);
        R(sb, px + dir * 44, py - 44, 6 * dir, 5, armorDark);
        // Hatch
        R(sb, px - 4, py - 52, 8, 5, armorDark);
        R(sb, px - 4, py - 52, 8, 1, detail);

        // Damage glow when low HP
        if (tank.Health < tank.MaxHealth / 3)
        {
            float glow = MathF.Sin(t * 10f) * 0.5f + 0.5f;
            int a = (int)(60 + glow * 100);
            R(sb, px - 24, py - 44, 48, 20, new Color(255, 60, 40, a));
        }
    }

    private void R(SpriteBatch sb, int x, int y, int w, int h, Color c)
    {
        if (w < 0) { x += w; w = -w; }
        sb.Draw(_pixel, new Rectangle(x, y, w, h), c);
    }
}
