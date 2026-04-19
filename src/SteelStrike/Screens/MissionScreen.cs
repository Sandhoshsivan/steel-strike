using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using SteelStrike.Audio;
using SteelStrike.Core;
using SteelStrike.Entities;
using SteelStrike.Graphics;
using SteelStrike.Levels;
using SteelStrike.Physics;
using SteelStrike.UI;

namespace SteelStrike.Screens;

public sealed class MissionScreen : GameScreen
{
    private Texture2D _pixel = null!;
    private PixelFont _font = null!;
    private Level _level = null!;
    private Soldier _hero = null!;
    private IMsInput _input = null!;
    private Camera2D _camera = null!;
    private AssetLoader _assets = null!;
    private FoxyHeroSprite _heroSprite = null!;
    private OpossumSprite _opossumSprite = null!;
    private TankSprite _tankSprite = null!;
    private SunnyLandBackground _slBackground = null!;
    private SunnyLandTileRenderer _slTiles = null!;
    private ArcadeHud _hud = null!;
    private ParticleSystem _particles = null!;
    private readonly ScreenShake _shake = new();
    private readonly HitPause _hitPause = new();
    private CrtOverlay _crt = null!;
    private Transition _transition = null!;
    private BulletPool _bullets = null!;
    private readonly List<RebelEnemy> _enemies = new();
    private readonly List<MsPickup> _pickups = new();
    private readonly List<Grenade> _grenades = new();
    private Vector2 _currentCheckpoint;
    private bool _missionComplete;
    private float _completeTimer;
    private bool _firedThisFrame;

    public string MissionId { get; }

    public MissionScreen(string missionId = "M1_DesertDeploy") => MissionId = missionId;

    public override void LoadContent(ContentManager content)
    {
        var gd = ScreenManager.GraphicsDevice;
        _pixel = new Texture2D(gd, 1, 1);
        _pixel.SetData(new[] { Color.White });
        _font = new PixelFont(_pixel);

        _level = MissionRegistry.Load(MissionId);
        _hero = new Soldier(_level.Spawn) { PlayerIndex = 0 };
        _currentCheckpoint = _level.Spawn;

        _bullets = new BulletPool(256);
        _hero.AttachBullets(_bullets);
        _hero.AttachGrenadeSpawner(SpawnGrenade);

        SpawnEntities();

        var vp = gd.Viewport;
        _camera = new Camera2D
        {
            ViewportSize = new Vector2(vp.Width, vp.Height),
            Position = _hero.Position,
            Bounds = _level.WorldBounds,
            Zoom = 2f,                 // Everything already 2x scale in world — keep 2x camera for chunky retro feel
        };
        _assets = new AssetLoader(gd);
        _heroSprite = new FoxyHeroSprite(_assets);
        _opossumSprite = new OpossumSprite(_assets);
        _tankSprite = new TankSprite(_pixel);
        _slBackground = new SunnyLandBackground(_assets, _pixel);
        _slTiles = new SunnyLandTileRenderer(_assets, _pixel);
        _hud = new ArcadeHud(_pixel, _font);
        _particles = new ParticleSystem(_pixel);
        _crt = new CrtOverlay(_pixel);
        _transition = new Transition(_pixel);
    }

    private void SpawnEntities()
    {
        _enemies.Clear();
        _pickups.Clear();
        _grenades.Clear();
        foreach (var s in _level.EntitySpawns)
        {
            switch (s.Kind)
            {
                case EntityKind.RebelGrunt: _enemies.Add(new RebelGrunt(s.Position)); break;
                case EntityKind.ProneShooter: _enemies.Add(new ProneShooter(s.Position)); break;
                case EntityKind.BossTank: _enemies.Add(new RebelTank(s.Position)); break;
                case EntityKind.PickupHeavyMG: _pickups.Add(new MsPickup(s.Position, PickupKind.HeavyMG)); break;
                case EntityKind.PickupShotgun: _pickups.Add(new MsPickup(s.Position, PickupKind.Shotgun)); break;
                case EntityKind.PickupRocket: _pickups.Add(new MsPickup(s.Position, PickupKind.RocketLauncher)); break;
                case EntityKind.PickupFlame: _pickups.Add(new MsPickup(s.Position, PickupKind.FlameShot)); break;
                case EntityKind.PickupGrenades: _pickups.Add(new MsPickup(s.Position, PickupKind.Grenades)); break;
                case EntityKind.PickupBonus: _pickups.Add(new MsPickup(s.Position, PickupKind.Bonus)); break;
            }
        }
    }

    private void SpawnGrenade(Vector2 pos, Vector2 vel, int ownerIdx)
    {
        // Reuse dead grenades or add new
        Grenade? slot = null;
        foreach (var g in _grenades) if (!g.Alive) { slot = g; break; }
        if (slot is null) { slot = new Grenade(); _grenades.Add(slot); }
        slot.Throw(pos, vel, ownerIdx);
        Game1.Audio?.Play(Sfx.Shoot, volume: 0.4f, pitch: -0.4f);
    }

    public override void UnloadContent() => _pixel.Dispose();

    public override void HandleInput(InputManager input, GameTime gameTime)
    {
        if (_input is null) _input = MsInputBinding.Default(input);
        if (input.PausePressed() && !_missionComplete) ScreenManager.Push(new PauseScreen());
    }

    public override void Update(GameTime gameTime)
    {
        if (_input is null) return;
        float dt = Time.DeltaSeconds(gameTime);

        _hitPause.Update(dt);
        _shake.Update(dt);
        _particles.Update(dt);
        _transition.Update(dt);

        if (!_hitPause.IsFrozen)
        {
            int bulletsBefore = _bullets.CountAlive();
            int healthBefore = _hero.Health;
            int livesBefore = _hero.Lives;
            _hero.Update(_input, _level.Grid, dt);
            _firedThisFrame = _bullets.CountAlive() > bulletsBefore;
            if (_firedThisFrame) Game1.Audio?.Play(Sfx.Shoot, volume: 0.45f);
            if (_hero.Lives < livesBefore)
            {
                Game1.Audio?.Play(Sfx.PlayerHurt, volume: 0.9f);
                _particles.EmitHit(_hero.Position, count: 24);
                _shake.Add(10f, 0.3f);
                _hitPause.Freeze(0.1f);
            }

            _bullets.Update(_level.Grid, dt);

            foreach (var e in _enemies)
            {
                if (!e.Alive) continue;
                e.Update(_hero.Position, _level.Grid, dt, _bullets);
            }

            foreach (var p in _pickups) p.Update(dt);

            // Grenades
            foreach (var g in _grenades)
            {
                if (!g.Alive) continue;
                g.Update(_level.Grid, dt);
                if (g.Exploded)
                {
                    ExplodeGrenade(g);
                    g.Alive = false;
                }
            }

            ResolveBulletEnemyHits();
            ResolveBulletPlayerHits();
            ResolveEnemyContact();
            CollectPickups();

            if (_hero.Lives > 0 && (_hero.State == SoldierState.Dead ||
                _hero.Position.Y > _level.Grid.Height * _level.Grid.TileSize + 200))
            {
                _hero.Respawn(_currentCheckpoint);
            }
        }

        // Camera
        var vp = ScreenManager.GraphicsDevice.Viewport;
        _camera.ViewportSize = new Vector2(vp.Width, vp.Height);
        _camera.Follow(_hero.Position, lerp: 0.12f);

        // Mission complete when hero reaches goal AND boss is dead
        if (!_missionComplete)
        {
            bool bossAlive = false;
            foreach (var e in _enemies) if (e is RebelTank && e.Alive) { bossAlive = true; break; }
            if (!bossAlive && Vector2.DistanceSquared(_hero.Position, _level.Goal) < 60 * 60)
            {
                _missionComplete = true;
                Game1.Audio?.Play(Sfx.Goal, volume: 0.9f);
            }
        }
        if (_missionComplete)
        {
            _completeTimer += dt;
            if (_completeTimer > 3.5f)
            {
                ScreenManager.Pop();
                ScreenManager.Push(new MainMenuScreen());
            }
        }

        if (_hero.Lives <= 0 && _hero.State == SoldierState.Dead && !_missionComplete)
        {
            _completeTimer += dt;
            if (_completeTimer > 4f)
            {
                ScreenManager.Pop();
                ScreenManager.Push(new MainMenuScreen());
            }
        }
    }

    private void ExplodeGrenade(Grenade g)
    {
        _particles.EmitHit(g.Position, count: 32);
        _particles.EmitSparkle(g.Position, count: 14);
        _shake.Add(14f, 0.4f);
        _hitPause.Freeze(0.08f);
        Game1.Audio?.Play(Sfx.Hit, volume: 1f, pitch: -0.4f);

        float rSq = Grenade.ExplosionRadius * Grenade.ExplosionRadius;
        foreach (var e in _enemies)
        {
            if (!e.Alive) continue;
            if (Vector2.DistanceSquared(e.Position, g.Position) > rSq) continue;
            if (e.Hit(Grenade.ExplosionDamage))
            {
                _hero.Score += e.ScoreValue;
                _particles.EmitHit(e.Position, count: 20);
            }
        }
    }

    private void ResolveBulletEnemyHits()
    {
        foreach (var b in _bullets.Bullets)
        {
            if (!b.Alive || b.Owner != BulletOwner.Player) continue;
            var ba = b.Aabb;
            foreach (var e in _enemies)
            {
                if (!e.Alive) continue;
                if (!e.Aabb.Intersects(ba)) continue;
                b.Alive = false;
                if (e.Hit(b.Damage))
                {
                    _hero.Score += e.ScoreValue;
                    _particles.EmitHit(e.Position, count: e is RebelTank ? 40 : 18);
                    _particles.EmitSparkle(e.Position, count: 6);
                    _shake.Add(e is RebelTank ? 10f : 5f, 0.18f);
                    _hitPause.Freeze(0.04f);
                    Game1.Audio?.Play(Sfx.Hit, volume: 0.85f);
                }
                else
                {
                    _particles.EmitHit(b.Position, count: 5);
                    Game1.Audio?.Play(Sfx.Hit, volume: 0.35f, pitch: 0.3f);
                }
                break;
            }
        }
    }

    private void ResolveBulletPlayerHits()
    {
        if (_hero.IsInvulnerable) return;
        foreach (var b in _bullets.Bullets)
        {
            if (!b.Alive || b.Owner != BulletOwner.Enemy) continue;
            if (!b.Aabb.Intersects(_hero.Aabb)) continue;
            b.Alive = false;
            int kb = b.Velocity.X > 0 ? 1 : -1;
            _hero.TakeDamage(kb);
            break;
        }
    }

    private void ResolveEnemyContact()
    {
        if (_hero.IsInvulnerable || _hero.State == SoldierState.Dead) return;
        foreach (var e in _enemies)
        {
            if (!e.Alive) continue;
            if (!e.Aabb.Intersects(_hero.Aabb)) continue;
            int kb = e.Position.X < _hero.Position.X ? 1 : -1;
            _hero.TakeDamage(kb);
            break;
        }
    }

    private void CollectPickups()
    {
        foreach (var p in _pickups)
        {
            if (p.TryCollect(_hero))
            {
                _particles.EmitSparkle(p.Position, count: 14);
                Game1.Audio?.Play(Sfx.Pickup, volume: 0.7f);
            }
        }
        _pickups.RemoveAll(p => !p.Alive);
    }

    public override void Draw(SpriteBatch sb, GameTime gameTime)
    {
        var gd = ScreenManager.GraphicsDevice;
        int vpW = gd.Viewport.Width, vpH = gd.Viewport.Height;
        float t = (float)gameTime.TotalGameTime.TotalSeconds;
        gd.Clear(new Color(20, 20, 30));

        // Real parallax background in screen space
        sb.Begin(samplerState: SamplerState.PointClamp, blendState: BlendState.NonPremultiplied);
        _slBackground.Draw(sb, _camera, vpW, vpH);
        sb.End();

        // World in camera space
        var viewBounds = new Rectangle((int)(_camera.Position.X - vpW / 2f) - 64, (int)(_camera.Position.Y - vpH / 2f) - 64, vpW + 128, vpH + 128);
        var view = _camera.GetViewMatrix() * Matrix.CreateTranslation(_shake.Offset.X, _shake.Offset.Y, 0f);

        sb.Begin(samplerState: SamplerState.PointClamp, blendState: BlendState.NonPremultiplied, transformMatrix: view);
        _slTiles.Draw(sb, _level.Grid, viewBounds);
        DrawGoal(sb, t);
        DrawPickups(sb);
        DrawGrenades(sb);
        DrawEnemies(sb, t);
        DrawBullets(sb);
        DrawHero(sb, t);
        _particles.Draw(sb);
        sb.End();

        // HUD + overlays in screen space
        sb.Begin(samplerState: SamplerState.PointClamp, blendState: BlendState.NonPremultiplied);
        _hud.Draw(sb, _hero, MissionIdPretty(), vpW);
        _crt.Draw(sb, vpW, vpH);
        if (_missionComplete) DrawMissionComplete(sb, vpW, vpH);
        else if (_hero.Lives <= 0 && _hero.State == SoldierState.Dead) DrawGameOver(sb, vpW, vpH);
        _transition.Draw(sb, vpW, vpH);
        sb.End();
    }

    private string MissionIdPretty() => MissionId.Replace("_", " ").Replace("M1 ", "M-1  ");

    private void DrawGoal(SpriteBatch sb, float t)
    {
        // Pulsing flag with stripes
        int gx = (int)_level.Goal.X;
        int gy = (int)_level.Goal.Y;
        var pole = new Color(72, 52, 28);
        sb.Draw(_pixel, new Rectangle(gx - 1, gy - 64, 2, 64), pole);
        // Flag
        int flagW = 24;
        var flagFg = new Color(220, 50, 50);
        var flagStar = new Color(255, 220, 120);
        sb.Draw(_pixel, new Rectangle(gx + 1, gy - 62, flagW, 16), flagFg);
        sb.Draw(_pixel, new Rectangle(gx + 1, gy - 62, flagW, 2), new Color(255, 120, 120));
        sb.Draw(_pixel, new Rectangle(gx + 1, gy - 48, flagW, 2), new Color(140, 20, 20));
        // Star centre
        sb.Draw(_pixel, new Rectangle(gx + flagW / 2, gy - 60, 4, 4), flagStar);
        sb.Draw(_pixel, new Rectangle(gx + flagW / 2 - 1, gy - 58, 6, 2), flagStar);
        // Glow
        int alpha = (int)(60 + MathF.Sin(t * 4f) * 30);
        sb.Draw(_pixel, new Rectangle(gx - 16, gy - 70, flagW + 32, 40), new Color(255, 220, 120, alpha));
    }

    private void DrawPickups(SpriteBatch sb)
    {
        foreach (var p in _pickups)
        {
            int px = (int)p.Position.X;
            int py = (int)(p.Position.Y + p.BobOffset);
            var boxC = new Color(50, 50, 60);
            var boxL = new Color(180, 180, 200);
            sb.Draw(_pixel, new Rectangle(px - 10, py - 18, 20, 20), boxC);
            sb.Draw(_pixel, new Rectangle(px - 10, py - 18, 20, 2), boxL);
            sb.Draw(_pixel, new Rectangle(px - 10, py - 2, 20, 2), new Color(30, 30, 40));
            string letter = p.Kind switch
            {
                PickupKind.HeavyMG => "H",
                PickupKind.Shotgun => "S",
                PickupKind.RocketLauncher => "R",
                PickupKind.FlameShot => "F",
                PickupKind.Grenades => "G",
                PickupKind.Bonus => "$",
                _ => "?"
            };
            var color = p.Kind switch
            {
                PickupKind.HeavyMG => new Color(255, 240, 120),
                PickupKind.Shotgun => new Color(255, 160, 80),
                PickupKind.RocketLauncher => new Color(255, 90, 60),
                PickupKind.FlameShot => new Color(255, 140, 40),
                PickupKind.Grenades => new Color(140, 220, 100),
                PickupKind.Bonus => new Color(255, 220, 120),
                _ => Color.White
            };
            _font.DrawCentered(sb, letter, new Vector2(px, py - 8), color, scale: 3);
        }
    }

    private void DrawGrenades(SpriteBatch sb)
    {
        foreach (var g in _grenades)
        {
            if (!g.Alive) continue;
            int gx = (int)g.Position.X;
            int gy = (int)g.Position.Y;
            sb.Draw(_pixel, new Rectangle(gx - 4, gy - 5, 8, 10), new Color(60, 84, 48));
            sb.Draw(_pixel, new Rectangle(gx - 4, gy - 5, 8, 1), new Color(88, 120, 68));
            sb.Draw(_pixel, new Rectangle(gx - 2, gy - 7, 4, 2), new Color(40, 50, 36));
            // Blinking fuse
            if ((int)(g.Fuse * 20f) % 2 == 0)
                sb.Draw(_pixel, new Rectangle(gx - 1, gy - 8, 2, 2), new Color(255, 60, 60));
        }
    }

    private void DrawEnemies(SpriteBatch sb, float t)
    {
        foreach (var e in _enemies)
        {
            if (!e.Alive) continue;
            switch (e)
            {
                case RebelTank: _tankSprite.Draw(sb, e, t); break;
                default: _opossumSprite.Draw(sb, e, t); break;
            }
        }
    }

    private void DrawBullets(SpriteBatch sb)
    {
        foreach (var b in _bullets.Bullets)
        {
            if (!b.Alive) continue;
            int x = (int)b.Position.X, y = (int)b.Position.Y;
            sb.Draw(_pixel, new Rectangle(x - b.Size / 2, y - b.Size / 2, b.Size, b.Size), b.Color);
            sb.Draw(_pixel, new Rectangle(x - 1, y - 1, 2, 2), Color.White);
            // Trail
            var v = b.Velocity;
            if (v.LengthSquared() > 0.001f)
            {
                v.Normalize();
                for (int i = 1; i <= 3; i++)
                {
                    int tx = x - (int)(v.X * i * 3);
                    int ty = y - (int)(v.Y * i * 3);
                    int a = 200 - i * 50;
                    sb.Draw(_pixel, new Rectangle(tx - 1, ty - 1, 2, 2), new Color(b.Color.R, b.Color.G, b.Color.B, a));
                }
            }
        }
    }

    private void DrawHero(SpriteBatch sb, float t)
    {
        _heroSprite.Draw(sb, _hero, t, _firedThisFrame);
    }

    private void DrawMissionComplete(SpriteBatch sb, int w, int h)
    {
        int a = (int)MathHelper.Clamp(_completeTimer * 300f, 0f, 200f);
        sb.Draw(_pixel, new Rectangle(0, 0, w, h), new Color(0, 0, 0, a));
        if (_completeTimer < 0.4f) return;
        _font.DrawCentered(sb, "MISSION COMPLETE", new Vector2(w / 2f, h / 3f), new Color(140, 255, 140), scale: 6);
        _font.DrawCentered(sb, $"SCORE {_hero.Score:D7}", new Vector2(w / 2f, h / 2f), Color.White, scale: 4);
    }

    private void DrawGameOver(SpriteBatch sb, int w, int h)
    {
        int a = (int)MathHelper.Clamp(_completeTimer * 300f, 0f, 220f);
        sb.Draw(_pixel, new Rectangle(0, 0, w, h), new Color(0, 0, 0, a));
        if (_completeTimer < 0.4f) return;
        _font.DrawCentered(sb, "GAME OVER", new Vector2(w / 2f, h / 3f), new Color(255, 70, 70), scale: 8);
        _font.DrawCentered(sb, $"FINAL SCORE {_hero.Score:D7}", new Vector2(w / 2f, h / 2f), Color.White, scale: 3);
    }
}
