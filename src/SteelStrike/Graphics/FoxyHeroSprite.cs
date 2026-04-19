using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SteelStrike.Entities;

namespace SteelStrike.Graphics;

/// <summary>
/// Hero renderer driven by real PNG frames from Sunny Land (Foxy).
/// Picks the right SpriteAnimation based on Soldier state.
/// </summary>
public sealed class FoxyHeroSprite
{
    // Tiles are 16-px PNG rendered as 32 world-px (implicit 2x). Hero must match
    // that scale so proportions stay consistent — Foxy ends up ~2 tiles tall.
    public const int Scale = 2;

    private readonly SpriteAnimation _idle;
    private readonly SpriteAnimation _run;
    private readonly SpriteAnimation _jump;
    private readonly SpriteAnimation _crouch;
    private readonly SpriteAnimation _hurt;
    private readonly SpriteAnimation _lookUp;

    public FoxyHeroSprite(AssetLoader assets)
    {
        const string root = "sunny-land/Sunny-land-files/Assets/Characters/Foxy/Sprites";
        _idle   = new SpriteAnimation(assets.LoadFrames(root + "/idle/player-idle-{0}.png", 4),  fps: 6);
        _run    = new SpriteAnimation(assets.LoadFrames(root + "/run/player-run-{0}.png", 6),    fps: 14);
        _jump   = new SpriteAnimation(assets.LoadFrames(root + "/jump/player-jump-{0}.png", 2),  fps: 8, loops: false);
        _crouch = new SpriteAnimation(assets.LoadFrames(root + "/crouch/player-crouch-{0}.png", 2), fps: 6);
        _hurt   = new SpriteAnimation(assets.LoadFrames(root + "/hurt/player-hurt-{0}.png", 2),  fps: 8);
        _lookUp = new SpriteAnimation(new[] { assets.Require(root + "/LookUp/lookUp.png") }, fps: 4);
    }

    public void Draw(SpriteBatch sb, Soldier hero, float totalSeconds, bool firedThisFrame)
    {
        // I-frame flicker
        if (hero.IsInvulnerable && ((int)(totalSeconds * 20f) & 1) == 0) return;

        bool flip = hero.Facing < 0;
        bool airborne = hero.State == SoldierState.Jump || hero.State == SoldierState.Fall;
        bool aimUp = hero.AimY < -0.4f && !airborne;

        SpriteAnimation anim;
        if (hero.State == SoldierState.Hurt) anim = _hurt;
        else if (airborne) anim = _jump;
        else if (hero.IsCrouching) anim = _crouch;
        else if (aimUp) anim = _lookUp;
        else if (hero.State == SoldierState.Run) anim = _run;
        else anim = _idle;

        anim.DrawFeetAnchored(sb, totalSeconds, (int)hero.Position.X, (int)hero.Position.Y, Scale, flip);
    }
}
