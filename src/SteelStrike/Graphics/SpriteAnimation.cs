using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SteelStrike.Graphics;

/// <summary>
/// Multi-frame animation driven by wall-clock time. Stateless — call Draw()
/// with the current seconds and it picks the right frame.
/// </summary>
public sealed class SpriteAnimation
{
    public Texture2D[] Frames { get; }
    public float FrameDuration { get; }
    public bool Loops { get; }

    public int FrameCount => Frames.Length;
    public float TotalDuration => Frames.Length * FrameDuration;

    public SpriteAnimation(Texture2D[] frames, float fps = 10f, bool loops = true)
    {
        Frames = frames;
        FrameDuration = 1f / fps;
        Loops = loops;
    }

    public Texture2D FrameAt(float seconds)
    {
        if (Frames.Length == 0) return null!;
        if (Frames.Length == 1) return Frames[0];

        float t = seconds / FrameDuration;
        int idx = Loops
            ? ((int)t % Frames.Length + Frames.Length) % Frames.Length
            : System.Math.Min((int)t, Frames.Length - 1);
        return Frames[idx];
    }

    /// <summary>Draw the current frame centred at (x, y) anchored to feet (frame bottom = y).</summary>
    public void DrawFeetAnchored(SpriteBatch sb, float seconds, int x, int y, int scale = 1, bool flipX = false, Color? tint = null)
    {
        var tex = FrameAt(seconds);
        if (tex is null) return;
        int w = tex.Width * scale, h = tex.Height * scale;
        var dest = new Rectangle(x - w / 2, y - h, w, h);
        sb.Draw(tex, dest, null, tint ?? Color.White, 0f, Vector2.Zero,
            flipX ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
    }
}
