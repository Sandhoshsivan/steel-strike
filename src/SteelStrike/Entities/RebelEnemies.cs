using System;
using Microsoft.Xna.Framework;
using SteelStrike.Levels;
using SteelStrike.Physics;

namespace SteelStrike.Entities;

public abstract class RebelEnemy : Entity
{
    public int MaxHealth { get; protected set; } = 1;
    public int Health { get; protected set; } = 1;
    public int ScoreValue { get; protected set; } = 100;

    protected RebelEnemy(Vector2 pos, Point size)
    {
        Position = pos;
        Size = size;
    }

    public abstract void Update(Vector2 nearestHero, TileGrid grid, float dt, BulletPool bullets);

    public bool Hit(int damage = 1)
    {
        if (!Alive) return false;
        Health -= damage;
        if (Health <= 0) { Alive = false; return true; }
        return false;
    }
}

/// <summary>Rebel grunt: runs toward player, fires basic bullets.</summary>
public sealed class RebelGrunt : RebelEnemy
{
    public const float MoveSpeed = 70f;
    public const float Gravity = 900f;
    public const float FireInterval = 1.1f;
    public const float SightRange = 420f;
    public const float PreferredRange = 180f;

    private float _fireTimer;
    private static readonly Color BulletColor = new(255, 140, 80);

    public RebelGrunt(Vector2 pos) : base(pos, new Point(18, 28))
    {
        MaxHealth = Health = 1;
        ScoreValue = 100;
        _fireTimer = 0.6f;
    }

    public override void Update(Vector2 nearestHero, TileGrid grid, float dt, BulletPool bullets)
    {
        if (!Alive) return;
        _fireTimer -= dt;

        float dx = nearestHero.X - Position.X;
        Facing = dx >= 0 ? 1 : -1;
        float dist = MathF.Abs(dx);

        // Approach to preferred range
        Velocity.Y = MathF.Min(Velocity.Y + Gravity * dt, 700f);
        if (dist > PreferredRange + 20f) Velocity.X = MathF.Sign(dx) * MoveSpeed;
        else if (dist < PreferredRange - 20f) Velocity.X = -MathF.Sign(dx) * MoveSpeed * 0.5f;
        else Velocity.X *= 0.85f;

        // Motion
        var aabb = Aabb;
        var xResult = CollisionResolver.MoveX(aabb, Velocity.X * dt, grid);
        if (xResult.HitAny) Velocity.X = 0f;
        aabb = xResult.NewAabb;
        var yResult = CollisionResolver.MoveY(aabb, Velocity.Y * dt, grid);
        if (yResult.HitPositive) Velocity.Y = 0f;
        aabb = yResult.NewAabb;
        SetAabbPosition(aabb);

        // Fire toward player in line of sight
        if (_fireTimer <= 0f && dist <= SightRange && MathF.Abs(nearestHero.Y - Position.Y) < 120f)
        {
            var muzzle = Position + new Vector2(Facing * 12f, -Size.Y * 0.6f);
            var dir = Vector2.Normalize(new Vector2(dx, (nearestHero.Y - 10f) - muzzle.Y));
            bullets.Spawn(muzzle, dir * 260f, BulletOwner.Enemy, BulletColor, -1, 2.0f, 1, 5);
            _fireTimer = FireInterval;
        }
    }
}

/// <summary>Prone enemy shooter: lies on the ground, fires horizontally, small hitbox.</summary>
public sealed class ProneShooter : RebelEnemy
{
    public const float FireInterval = 0.9f;
    public const float SightRange = 500f;
    private float _fireTimer;
    private static readonly Color BulletColor = new(255, 140, 80);

    public ProneShooter(Vector2 pos) : base(pos, new Point(22, 14))
    {
        MaxHealth = Health = 1;
        ScoreValue = 150;
        _fireTimer = 0.3f;
    }

    public override void Update(Vector2 nearestHero, TileGrid grid, float dt, BulletPool bullets)
    {
        if (!Alive) return;
        float dx = nearestHero.X - Position.X;
        Facing = dx >= 0 ? 1 : -1;
        _fireTimer -= dt;

        // Keep grounded (falls if no floor underneath)
        Velocity.Y = MathF.Min(Velocity.Y + 800f * dt, 600f);
        var aabb = Aabb;
        var yResult = CollisionResolver.MoveY(aabb, Velocity.Y * dt, grid);
        if (yResult.HitPositive) Velocity.Y = 0f;
        SetAabbPosition(yResult.NewAabb);

        if (_fireTimer <= 0f && MathF.Abs(dx) <= SightRange && MathF.Abs(nearestHero.Y - Position.Y) < 100f)
        {
            var muzzle = Position + new Vector2(Facing * 14f, -Size.Y * 0.4f);
            var dir = new Vector2(Facing, 0);
            bullets.Spawn(muzzle, dir * 300f, BulletOwner.Enemy, BulletColor, -1, 2.4f, 1, 5);
            _fireTimer = FireInterval;
        }
    }
}

/// <summary>Mini-boss Rebel Tank: slow horizontal travel, fires cannon shells + turret MG. Many HP.</summary>
public sealed class RebelTank : RebelEnemy
{
    public const float Speed = 30f;
    public const float CannonInterval = 2.2f;
    public const float MgInterval = 0.18f;
    public const int StartHealth = 30;

    private float _cannonTimer;
    private float _mgTimer;
    private float _mgBurstRemaining;

    public RebelTank(Vector2 pos) : base(pos, new Point(96, 60))
    {
        MaxHealth = Health = StartHealth;
        ScoreValue = 5000;
        Facing = -1;    // faces left by default (heroes approach from left in M-1)
    }

    public override void Update(Vector2 nearestHero, TileGrid grid, float dt, BulletPool bullets)
    {
        if (!Alive) return;
        _cannonTimer -= dt;
        _mgTimer -= dt;

        // Slow advance toward hero on X, stay grounded
        float dx = nearestHero.X - Position.X;
        if (MathF.Abs(dx) > 200f) { Facing = dx >= 0 ? 1 : -1; Velocity.X = Facing * Speed; }
        else Velocity.X *= 0.9f;

        Velocity.Y = MathF.Min(Velocity.Y + 900f * dt, 700f);
        var aabb = Aabb;
        var xResult = CollisionResolver.MoveX(aabb, Velocity.X * dt, grid);
        if (xResult.HitAny) Velocity.X = 0f;
        aabb = xResult.NewAabb;
        var yResult = CollisionResolver.MoveY(aabb, Velocity.Y * dt, grid);
        if (yResult.HitPositive) Velocity.Y = 0f;
        SetAabbPosition(yResult.NewAabb);

        // Cannon shell (big damage, arcs a bit via gravity on bullet)
        if (_cannonTimer <= 0f)
        {
            var muzzle = Position + new Vector2(Facing * 46f, -Size.Y * 0.6f);
            var dir = Vector2.Normalize((nearestHero - new Vector2(0, 20)) - muzzle);
            bullets.Spawn(muzzle, dir * 380f, BulletOwner.Enemy, new Color(255, 100, 80), -1, 2.8f, 3, 9);
            _cannonTimer = CannonInterval;
        }

        // Turret MG burst
        if (_mgTimer <= 0f)
        {
            if (_mgBurstRemaining <= 0f && MathF.Abs(dx) < 500f) _mgBurstRemaining = 6;
            if (_mgBurstRemaining > 0)
            {
                var muzzle = Position + new Vector2(Facing * 36f, -Size.Y * 0.85f);
                var rng = new Random();
                float spread = (float)(rng.NextDouble() - 0.5) * 0.12f;
                var toHero = (nearestHero - muzzle);
                if (toHero.LengthSquared() < 0.01f) toHero = new Vector2(Facing, 0);
                var dir = Vector2.Normalize(toHero);
                var rotated = new Vector2(
                    dir.X * MathF.Cos(spread) - dir.Y * MathF.Sin(spread),
                    dir.X * MathF.Sin(spread) + dir.Y * MathF.Cos(spread));
                bullets.Spawn(muzzle, rotated * 320f, BulletOwner.Enemy, new Color(255, 180, 100), -1, 2.0f, 1, 5);
                _mgTimer = MgInterval;
                _mgBurstRemaining--;
            }
            else { _mgTimer = 1.0f; }
        }
    }
}
