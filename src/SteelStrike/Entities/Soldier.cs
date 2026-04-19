using System;
using Microsoft.Xna.Framework;
using SteelStrike.Core;
using SteelStrike.Levels;
using SteelStrike.Physics;

namespace SteelStrike.Entities;

public enum SoldierState { Idle, Run, Jump, Fall, Crouch, Hurt, Dead }

/// <summary>
/// Metal Slug-style soldier hero. Classic platformer feel + run-and-gun controls.
/// Weapon pickups rotate the current weapon; ammo-limited (except pistol).
/// Separate aim axis (up/down) lets you shoot diagonally / vertically like MS.
/// </summary>
public sealed class Soldier : Entity
{
    // Movement — heavier feel than Sun of Elegance, MS soldier is grounded
    public const float RunSpeed = 170f;
    public const float Acceleration = 1600f;
    public const float AirAcceleration = 900f;
    public const float Friction = 1800f;
    public const float Gravity = 1500f;
    public const float MaxFallSpeed = 720f;
    public const float JumpImpulse = 470f;
    public const float JumpCutFactor = 0.4f;
    public const float CoyoteTime = 0.10f;
    public const float JumpBuffer = 0.10f;
    public const float HurtDuration = 0.30f;
    public const float HurtKnockbackX = 150f;
    public const float HurtKnockbackY = -220f;
    public const float HurtInvulnerability = 1.1f;
    public const float GrenadeArmCooldown = 0.35f;

    public SoldierState State { get; private set; } = SoldierState.Idle;
    public int MaxHealth { get; } = 1;       // Metal Slug: 1-hit death, lives system instead
    public int Health { get; private set; }
    public int Lives { get; set; } = 3;
    public int Score { get; set; }
    public int PlayerIndex { get; set; }

    public WeaponType CurrentWeapon { get; private set; } = WeaponType.Pistol;
    public int WeaponAmmo { get; private set; } = -1;       // -1 = infinite for pistol
    public int Grenades { get; set; } = 10;
    public float AimY { get; private set; }                  // -1 up, +1 down

    private float _coyoteTimer;
    private float _jumpBufferTimer;
    private float _hurtTimer;
    private float _invulnTimer;
    private float _shootTimer;
    private float _grenadeCooldown;
    private bool _jumpHeldSinceImpulse;
    private BulletPool? _bullets;
    private System.Action<Vector2, Vector2, int>? _grenadeSpawn;  // (pos, vel, ownerIdx)

    public Soldier(Vector2 spawn)
    {
        Position = spawn;
        Size = new Point(18, 30);
        Health = MaxHealth;
        Facing = 1;
    }

    public void AttachBullets(BulletPool bullets) => _bullets = bullets;
    public void AttachGrenadeSpawner(System.Action<Vector2, Vector2, int> spawner) => _grenadeSpawn = spawner;
    public bool IsInvulnerable => _invulnTimer > 0f;
    public bool IsCrouching => State == SoldierState.Crouch;

    public void PickUpWeapon(WeaponType type, int ammoOverride = -1)
    {
        CurrentWeapon = type;
        var stats = WeaponStats.For(type);
        WeaponAmmo = ammoOverride > 0 ? ammoOverride : stats.AmmoCount;
        _shootTimer = 0f;
    }

    public void AddGrenades(int n) => Grenades = Math.Min(Grenades + n, 30);

    public void Update(IMsInput input, TileGrid grid, float dt)
    {
        TickTimers(dt);
        AimY = input.AimAxisY();

        if (State == SoldierState.Dead) return;
        if (State == SoldierState.Hurt) { HurtUpdate(grid, dt); return; }

        HandleShooting(input, dt);
        HandleGrenade(input, dt);

        float move = input.MoveAxisX();
        if (move != 0f) Facing = move > 0 ? 1 : -1;

        bool grounded = CollisionResolver.IsGrounded(Aabb, grid);
        if (grounded) _coyoteTimer = CoyoteTime;
        if (input.JumpPressed()) _jumpBufferTimer = JumpBuffer;

        bool crouchInput = input.CrouchHeld() && grounded;

        // Movement
        if (crouchInput)
        {
            // Slow to stop while crouching
            if (Velocity.X > 0) Velocity.X = Math.Max(0, Velocity.X - Friction * 2f * dt);
            else if (Velocity.X < 0) Velocity.X = Math.Min(0, Velocity.X + Friction * 2f * dt);
        }
        else
        {
            float targetVx = move * RunSpeed;
            float accel = grounded ? Acceleration : AirAcceleration;
            if (move == 0f)
            {
                float fric = (grounded ? Friction : AirAcceleration) * dt;
                if (Velocity.X > 0) Velocity.X = Math.Max(0, Velocity.X - fric);
                else if (Velocity.X < 0) Velocity.X = Math.Min(0, Velocity.X + fric);
            }
            else
            {
                Velocity.X = MoveToward(Velocity.X, targetVx, accel * dt);
            }
        }

        // Jump
        if (_jumpBufferTimer > 0f && _coyoteTimer > 0f && !crouchInput)
        {
            Velocity.Y = -JumpImpulse;
            _jumpHeldSinceImpulse = true;
            _jumpBufferTimer = 0f;
            _coyoteTimer = 0f;
            grounded = false;
        }
        if (!input.JumpHeld() && _jumpHeldSinceImpulse && Velocity.Y < 0f)
        {
            Velocity.Y *= JumpCutFactor;
            _jumpHeldSinceImpulse = false;
        }

        // Gravity
        Velocity.Y = Math.Min(Velocity.Y + Gravity * dt, MaxFallSpeed);

        // Apply motion
        ApplyMotion(grid, dt);
        ResolveSpikes(grid);
        UpdateStateFromMotion(move, CollisionResolver.IsGrounded(Aabb, grid), crouchInput);
    }

    private void HandleShooting(IMsInput input, float dt)
    {
        if (_bullets is null) return;
        if (_shootTimer > 0f || !input.ShootHeld()) return;

        var stats = WeaponStats.For(CurrentWeapon);
        // Out of ammo? drop back to pistol
        if (WeaponAmmo == 0 && CurrentWeapon != WeaponType.Pistol) { PickUpWeapon(WeaponType.Pistol); return; }

        _shootTimer = 1f / stats.FireRate;

        // Compute base direction from facing + aim
        float baseAngle;
        if (AimY < -0.4f) baseAngle = Facing > 0 ? -MathF.PI / 4f : -3f * MathF.PI / 4f;    // diag up
        else if (AimY < -0.8f) baseAngle = -MathF.PI / 2f;                                  // straight up
        else baseAngle = Facing > 0 ? 0f : MathF.PI;

        // Straight up if motionless and aiming up
        if (AimY < -0.4f && Math.Abs(Velocity.X) < 1f && !input.MoveHeld())
            baseAngle = -MathF.PI / 2f;

        int shots = Math.Max(1, stats.BulletsPerShot);
        float spread = stats.SpreadRadians;

        var muzzle = new Vector2(
            Position.X + Facing * 14f,
            Position.Y - Size.Y * (IsCrouching ? 0.35f : 0.65f));
        if (baseAngle < 0) muzzle.Y -= 6; // higher for aim-up

        var rng = new Random();
        for (int i = 0; i < shots; i++)
        {
            float offset = shots == 1 ? 0f : ((i / (shots - 1f)) - 0.5f) * spread * 2f;
            float jitter = (float)(rng.NextDouble() - 0.5) * spread;
            float angle = baseAngle + offset + jitter;
            var vel = new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * stats.BulletSpeed;
            _bullets.Spawn(muzzle, vel, BulletOwner.Player, stats.BulletColor, PlayerIndex, stats.BulletLife, stats.Damage, stats.BulletSize);
        }

        if (WeaponAmmo > 0) WeaponAmmo--;
    }

    private void HandleGrenade(IMsInput input, float dt)
    {
        if (_grenadeSpawn is null) return;
        if (_grenadeCooldown > 0f) return;
        if (!input.GrenadePressed() || Grenades <= 0) return;

        Grenades--;
        _grenadeCooldown = GrenadeArmCooldown;
        // Arc throw: diagonal up-forward
        var velocity = new Vector2(Facing * 280f, -380f);
        if (AimY < -0.4f) velocity = new Vector2(Facing * 120f, -460f); // more vertical when aiming up
        _grenadeSpawn(new Vector2(Position.X + Facing * 6f, Position.Y - Size.Y * 0.6f), velocity, PlayerIndex);
    }

    private void ApplyMotion(TileGrid grid, float dt)
    {
        var aabb = Aabb;
        var xResult = CollisionResolver.MoveX(aabb, Velocity.X * dt, grid);
        if (xResult.HitAny) Velocity.X = 0f;
        aabb = xResult.NewAabb;

        var yResult = CollisionResolver.MoveY(aabb, Velocity.Y * dt, grid);
        if (yResult.HitPositive && Velocity.Y > 0f) Velocity.Y = 0f;
        if (yResult.HitNegative && Velocity.Y < 0f) Velocity.Y = 0f;
        aabb = yResult.NewAabb;

        SetAabbPosition(aabb);
    }

    private void HurtUpdate(TileGrid grid, float dt)
    {
        Velocity.Y = Math.Min(Velocity.Y + Gravity * dt, MaxFallSpeed);
        ApplyMotion(grid, dt);
        if (_hurtTimer <= 0f)
            State = CollisionResolver.IsGrounded(Aabb, grid) ? SoldierState.Idle : SoldierState.Fall;
    }

    private void ResolveSpikes(TileGrid grid)
    {
        if (IsInvulnerable) return;
        if (CollisionResolver.TouchesSpike(Aabb, grid)) TakeDamage(Facing * -1);
    }

    public bool TakeDamage(int knockbackDirection)
    {
        if (IsInvulnerable || State == SoldierState.Dead) return false;
        // Metal Slug: 1-hit death, but lose a life; invulnerable respawn
        Lives--;
        if (Lives <= 0)
        {
            Health = 0;
            State = SoldierState.Dead;
            Velocity = new Vector2(knockbackDirection * HurtKnockbackX, HurtKnockbackY);
            return true;
        }
        _invulnTimer = HurtInvulnerability;
        _hurtTimer = HurtDuration;
        Velocity = new Vector2(knockbackDirection * HurtKnockbackX, HurtKnockbackY);
        State = SoldierState.Hurt;
        return true;
    }

    public void Respawn(Vector2 spawn)
    {
        Position = spawn;
        Velocity = Vector2.Zero;
        Health = MaxHealth;
        State = SoldierState.Idle;
        _invulnTimer = 1.2f;
        _coyoteTimer = _jumpBufferTimer = _hurtTimer = _shootTimer = _grenadeCooldown = 0f;
        // Keep current weapon? Metal Slug resets to pistol on death.
        if (Lives > 0) PickUpWeapon(WeaponType.Pistol);
    }

    private void UpdateStateFromMotion(float move, bool grounded, bool crouchInput)
    {
        if (State == SoldierState.Hurt || State == SoldierState.Dead) return;

        if (grounded)
        {
            if (crouchInput) State = SoldierState.Crouch;
            else if (Math.Abs(Velocity.X) > 10f && move != 0f) State = SoldierState.Run;
            else State = SoldierState.Idle;
        }
        else
        {
            State = Velocity.Y < 0 ? SoldierState.Jump : SoldierState.Fall;
        }
    }

    private void TickTimers(float dt)
    {
        _coyoteTimer = Math.Max(0f, _coyoteTimer - dt);
        _jumpBufferTimer = Math.Max(0f, _jumpBufferTimer - dt);
        _hurtTimer = Math.Max(0f, _hurtTimer - dt);
        _invulnTimer = Math.Max(0f, _invulnTimer - dt);
        _shootTimer = Math.Max(0f, _shootTimer - dt);
        _grenadeCooldown = Math.Max(0f, _grenadeCooldown - dt);
    }

    private static float MoveToward(float current, float target, float maxDelta)
    {
        if (Math.Abs(target - current) <= maxDelta) return target;
        return current + Math.Sign(target - current) * maxDelta;
    }
}

public interface IMsInput
{
    float MoveAxisX();
    float AimAxisY();
    bool MoveHeld();
    bool JumpPressed();
    bool JumpHeld();
    bool CrouchHeld();
    bool ShootPressed();
    bool ShootHeld();
    bool GrenadePressed();
    bool PausePressed();
}
