using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SteelStrike.Entities;

namespace SteelStrike.Graphics;

/// <summary>Real PNG opossum enemy (from Sunny Land) used as a rebel grunt.</summary>
public sealed class OpossumSprite
{
    public const int Scale = 2;
    private readonly SpriteAnimation _walk;

    public OpossumSprite(AssetLoader assets)
    {
        const string root = "sunny-land/Sunny-land-files/Assets/Characters/Opossum/opossum";
        _walk = new SpriteAnimation(assets.LoadFrames(root + "/opossum-{0}.png", 6), fps: 8);
    }

    public void Draw(SpriteBatch sb, RebelEnemy e, float totalSeconds)
    {
        if (!e.Alive) return;
        _walk.DrawFeetAnchored(sb, totalSeconds, (int)e.Position.X, (int)e.Position.Y, Scale, flipX: e.Facing < 0);
    }
}
