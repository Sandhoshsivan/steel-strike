using System;
using Microsoft.Xna.Framework;

namespace SteelStrike.Entities;

public enum PickupKind { HeavyMG, Shotgun, RocketLauncher, FlameShot, Grenades, Bonus }

public sealed class MsPickup : Entity
{
    public PickupKind Kind { get; }
    private float _bobT;
    public float BobOffset { get; private set; }

    public MsPickup(Vector2 pos, PickupKind kind)
    {
        Position = pos;
        Kind = kind;
        Size = new Point(18, 18);
    }

    public void Update(float dt)
    {
        _bobT += dt;
        BobOffset = MathF.Sin(_bobT * 3f) * 2f;
    }

    /// <summary>Apply to the soldier. Returns true if consumed.</summary>
    public bool TryCollect(Soldier hero)
    {
        if (!Alive) return false;
        var pickupRect = new Rectangle((int)Position.X - Size.X / 2, (int)Position.Y - Size.Y, Size.X, Size.Y);
        if (!pickupRect.Intersects(hero.Aabb)) return false;

        switch (Kind)
        {
            case PickupKind.HeavyMG: hero.PickUpWeapon(WeaponType.HeavyMG); break;
            case PickupKind.Shotgun: hero.PickUpWeapon(WeaponType.Shotgun); break;
            case PickupKind.RocketLauncher: hero.PickUpWeapon(WeaponType.RocketLauncher); break;
            case PickupKind.FlameShot: hero.PickUpWeapon(WeaponType.FlameShot); break;
            case PickupKind.Grenades: hero.AddGrenades(5); break;
            case PickupKind.Bonus: hero.Score += 1000; break;
        }
        Alive = false;
        return true;
    }
}
