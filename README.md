# Steel Strike

A 2D side-scrolling run-and-gun platformer in **C# / .NET + MonoGame**, inspired
by Metal Slug. Real pixel-art assets, real parallax world, grenades, weapon
pickups, rebel enemies, boss tank.

![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)

## What's in it

- **Soldier hero** with run/jump/crouch/aim-up animations
- **Rifle + pickup weapons:** Heavy MG, Shotgun, Rocket Launcher, Flame Shot
- **Grenades** — arc projectile, bounces, blast-radius splash damage
- **Rebel enemies:** roaming grunts, prone shooters, and a boss tank
- **Parallax desert world** — 3-layer Sunny Land background + house/tree props
- **Arcade HUD** — score, lives, weapon icon, grenade counter, mission label
- **CRT overlay** + chiptune SFX + real OGG music loop
- **Pause, game-over, mission-complete** screens

## Controls

| Action | Key |
|---|---|
| Move | A / D |
| Aim up | W |
| Crouch | S |
| Jump | Space |
| Shoot (hold to auto-fire) | J |
| Grenade | K |
| Pause | Esc |

## Tech stack

- **.NET 9**, MonoGame 3.8.4 DesktopGL
- Runtime asset loading — PNG sprite sheets via `Texture2D.FromStream`, OGG music via `Song.FromUri`. No MGCB Content Pipeline needed for game assets.
- Custom engine modules ported from my earlier project — swept AABB collision, screen stack, input manager, particle system, screen shake, hit-pause, pixel font, CRT overlay.

## Run from source

Requires .NET 9 SDK.

```bash
dotnet run --project src/SteelStrike
```

## Project layout

```
src/SteelStrike/
├── Core/            # ScreenManager, Input, Camera, Time, HitPause
├── Entities/        # Soldier, RebelGrunt, ProneShooter, RebelTank, Grenade, Bullet, Pickup, Weapons
├── Physics/         # CollisionResolver (swept AABB)
├── Graphics/        # AssetLoader, SpriteAnimation, FoxyHeroSprite, OpossumSprite, SunnyLandTileRenderer, SunnyLandBackground, PixelFont, CrtOverlay, ParticleSystem, ScreenShake, Transition, GlowRenderer
├── Levels/          # TileGrid, Level, AsciiLevelLoader, MissionRegistry
├── Audio/           # AudioManager, SfxSynth (procedural SFX), MusicSynth (chiptune), OggMusic
├── UI/              # ArcadeHud, Menu widget
├── Screens/         # MainMenuScreen, MissionScreen, PauseScreen
└── Content/assets/  # Third-party art + music (see LICENSE for attribution)
```

## Credits — third-party assets

- **Sunny Land** art pack by [ansimuz](https://ansimuz.itch.io/sunny-land-pixel-game-art) — CC0
- **Sunny Land Music** by Pascal Belisle — see bundled public-license.pdf
- **Warped Shooting FX** by [ansimuz](https://ansimuz.itch.io/warped-shooting-fx) — CC-BY
- **Pixel Adventure 1** by [Pixel Frog](https://pixelfrog-assets.itch.io/pixel-adventure-1) — CC0

Engine code and game design © 2026 Sandhosh Sivan under MIT (see LICENSE).
