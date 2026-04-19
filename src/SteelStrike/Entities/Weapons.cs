using System;
using Microsoft.Xna.Framework;

namespace SteelStrike.Entities;

public enum WeaponType { Pistol, HeavyMG, Shotgun, RocketLauncher, FlameShot }

public readonly record struct WeaponStats(
    float FireRate,      // shots per second
    float BulletSpeed,
    float BulletLife,
    int Damage,
    int BulletSize,
    int BulletsPerShot,  // shotgun = 4+
    float SpreadRadians, // cone angle
    Color BulletColor,
    int AmmoCount)       // -1 = infinite (pistol)
{
    public static WeaponStats For(WeaponType w) => w switch
    {
        WeaponType.Pistol         => new(6f,  560f, 0.9f, 1, 5, 1, 0.00f, new Color(255, 230, 140), AmmoCount: -1),
        WeaponType.HeavyMG        => new(14f, 640f, 0.7f, 1, 5, 1, 0.04f, new Color(255, 230, 140), AmmoCount: 200),
        WeaponType.Shotgun        => new(2.5f,520f, 0.45f,2, 6, 5, 0.30f, new Color(255, 160, 80),  AmmoCount: 30),
        WeaponType.RocketLauncher => new(1.5f,420f, 1.4f, 4, 9, 1, 0.00f, new Color(255, 90, 60),   AmmoCount: 15),
        WeaponType.FlameShot      => new(10f, 360f, 0.4f, 1, 7, 1, 0.05f, new Color(255, 140, 40),  AmmoCount: 120),
        _ => new(4f, 500f, 1f, 1, 4, 1, 0f, Color.White, -1),
    };

    public static string Label(WeaponType w) => w switch
    {
        WeaponType.Pistol         => "PISTOL",
        WeaponType.HeavyMG        => "H",
        WeaponType.Shotgun        => "S",
        WeaponType.RocketLauncher => "R",
        WeaponType.FlameShot      => "F",
        _ => "?"
    };
}
