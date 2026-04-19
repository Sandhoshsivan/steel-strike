using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SteelStrike.Entities;
using SteelStrike.Graphics;

namespace SteelStrike.UI;

/// <summary>
/// Metal Slug arcade HUD — top strip with score, lives, weapon icon, grenade count,
/// mission label. Clean 16-bit arcade feel.
/// </summary>
public sealed class ArcadeHud
{
    private readonly Texture2D _pixel;
    private readonly PixelFont _font;

    public ArcadeHud(Texture2D pixel, PixelFont font)
    {
        _pixel = pixel;
        _font = font;
    }

    public void Draw(SpriteBatch sb, Soldier hero, string missionLabel, int viewportW)
    {
        // Translucent black bar
        sb.Draw(_pixel, new Rectangle(0, 0, viewportW, 60), new Color(0, 0, 0, 200));
        // Olive strip at the bottom
        sb.Draw(_pixel, new Rectangle(0, 58, viewportW, 2), new Color(108, 124, 72));

        // P1 portrait (little beret icon) + score
        DrawPortraitIcon(sb, 16, 18);
        _font.Draw(sb, "P1", new Vector2(44, 12), new Color(220, 90, 80), scale: 2);
        _font.Draw(sb, $"SCORE {hero.Score:D7}", new Vector2(44, 32), Color.White, scale: 3);

        // Lives (x2 style)
        int livesX = 340;
        _font.Draw(sb, "x", new Vector2(livesX, 20), new Color(220, 220, 220), scale: 3);
        _font.Draw(sb, hero.Lives.ToString(), new Vector2(livesX + 16, 20), new Color(255, 220, 120), scale: 4);

        // Weapon icon + name + ammo
        int weaponX = 500;
        DrawWeaponIcon(sb, weaponX, 12, hero.CurrentWeapon);
        _font.Draw(sb, WeaponStats.Label(hero.CurrentWeapon), new Vector2(weaponX + 42, 12), new Color(255, 230, 140), scale: 3);
        string ammo = hero.WeaponAmmo >= 0 ? hero.WeaponAmmo.ToString() : "INF";
        _font.Draw(sb, ammo, new Vector2(weaponX + 42, 34), new Color(200, 200, 210), scale: 2);

        // Grenade count
        int grenadeX = 720;
        DrawGrenadeIcon(sb, grenadeX, 18);
        _font.Draw(sb, hero.Grenades.ToString(), new Vector2(grenadeX + 22, 18), new Color(220, 220, 220), scale: 4);

        // Mission label on the right
        int labelW = _font.MeasureWidth(missionLabel, scale: 3);
        _font.Draw(sb, missionLabel, new Vector2(viewportW - labelW - 20, 22), new Color(255, 230, 140), scale: 3);
    }

    private void DrawPortraitIcon(SpriteBatch sb, int x, int y)
    {
        // Tiny beret + face
        sb.Draw(_pixel, new Rectangle(x, y, 20, 20), new Color(40, 40, 40));
        sb.Draw(_pixel, new Rectangle(x + 3, y + 6, 14, 10), new Color(252, 212, 172));
        sb.Draw(_pixel, new Rectangle(x + 2, y + 2, 16, 4), new Color(192, 36, 44));
        sb.Draw(_pixel, new Rectangle(x + 6, y + 10, 2, 2), Color.Black);
        sb.Draw(_pixel, new Rectangle(x + 12, y + 10, 2, 2), Color.Black);
    }

    private void DrawWeaponIcon(SpriteBatch sb, int x, int y, WeaponType w)
    {
        // Little icon box with weapon-specific color
        var box = new Color(50, 50, 60);
        sb.Draw(_pixel, new Rectangle(x, y, 32, 32), box);
        sb.Draw(_pixel, new Rectangle(x, y, 32, 2), new Color(200, 200, 200));
        sb.Draw(_pixel, new Rectangle(x, y + 30, 32, 2), new Color(100, 100, 100));
        // Rifle symbol
        var metal = new Color(40, 36, 32);
        var wood = new Color(100, 60, 36);
        sb.Draw(_pixel, new Rectangle(x + 4, y + 14, 24, 4), metal);
        sb.Draw(_pixel, new Rectangle(x + 2, y + 15, 4, 5), wood);
        sb.Draw(_pixel, new Rectangle(x + 8, y + 12, 2, 2), metal);
        // Weapon-specific accent
        Color accent = w switch
        {
            WeaponType.HeavyMG => new Color(255, 240, 120),
            WeaponType.Shotgun => new Color(255, 160, 80),
            WeaponType.RocketLauncher => new Color(255, 90, 60),
            WeaponType.FlameShot => new Color(255, 140, 40),
            _ => new Color(255, 255, 255),
        };
        sb.Draw(_pixel, new Rectangle(x + 24, y + 22, 4, 4), accent);
    }

    private void DrawGrenadeIcon(SpriteBatch sb, int x, int y)
    {
        // Little pineapple grenade
        sb.Draw(_pixel, new Rectangle(x, y + 2, 10, 14), new Color(60, 84, 48));
        sb.Draw(_pixel, new Rectangle(x, y + 2, 10, 2), new Color(88, 120, 68));
        sb.Draw(_pixel, new Rectangle(x + 2, y, 6, 3), new Color(40, 50, 36));
        sb.Draw(_pixel, new Rectangle(x + 4, y - 2, 2, 3), new Color(200, 200, 120));  // pull ring
        // Grid stripes
        for (int i = 3; i < 14; i += 3)
            sb.Draw(_pixel, new Rectangle(x, y + i, 10, 1), new Color(40, 56, 32));
    }
}
