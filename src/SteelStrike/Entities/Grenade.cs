using System;
using Microsoft.Xna.Framework;
using SteelStrike.Levels;
using SteelStrike.Physics;

namespace SteelStrike.Entities;

/// <summary>
/// Hand grenade — arc projectile. Applies gravity, bounces off solid tiles, explodes on contact/fuse.
/// Big splash damage + screen shake.
/// </summary>
public sealed class Grenade
{
    public const float Gravity = 800f;
    public const float FuseTime = 1.2f;
    public const float ExplosionRadius = 72f;
    public const int ExplosionDamage = 4;
    public const float BounceDamp = 0.4f;

    public Vector2 Position;
    public Vector2 Velocity;
    public float Fuse;
    public bool Alive;
    public bool Exploded;
    public int OwnerPlayerIndex;

    public Rectangle Aabb => new((int)Position.X - 5, (int)Position.Y - 5, 10, 10);

    public void Throw(Vector2 origin, Vector2 velocity, int playerIndex)
    {
        Position = origin;
        Velocity = velocity;
        Fuse = FuseTime;
        Alive = true;
        Exploded = false;
        OwnerPlayerIndex = playerIndex;
    }

    public void Update(TileGrid grid, float dt)
    {
        if (!Alive || Exploded) return;
        Fuse -= dt;
        if (Fuse <= 0f) { Exploded = true; return; }

        Velocity.Y = MathF.Min(Velocity.Y + Gravity * dt, 800f);

        // Move X
        var aabb = new Rectangle((int)Position.X - 4, (int)Position.Y - 4, 8, 8);
        var xResult = CollisionResolver.MoveX(aabb, Velocity.X * dt, grid);
        if (xResult.HitAny) Velocity.X = -Velocity.X * BounceDamp;
        aabb = xResult.NewAabb;

        // Move Y
        var yResult = CollisionResolver.MoveY(aabb, Velocity.Y * dt, grid);
        if (yResult.HitPositive)
        {
            Velocity.Y = -Velocity.Y * BounceDamp;
            Velocity.X *= 0.85f;
        }
        else if (yResult.HitNegative) Velocity.Y = -Velocity.Y * BounceDamp;
        aabb = yResult.NewAabb;

        Position = new Vector2(aabb.X + aabb.Width / 2f, aabb.Y + aabb.Height / 2f);
    }
}
