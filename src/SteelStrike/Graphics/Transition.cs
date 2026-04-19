using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SteelStrike.Graphics;

/// <summary>
/// Fade overlay used by screens. Starts opaque, fades to clear over Duration on Enter;
/// trigger FadeOut to cover the screen before navigating away.
/// </summary>
public sealed class Transition
{
    private readonly Texture2D _pixel;
    public float Duration { get; set; } = 0.35f;
    private float _t;
    private int _direction;  // -1 = fade out (increasing alpha), +1 = fade in (decreasing alpha), 0 = idle

    public bool IsFadingOut => _direction < 0;
    public float Alpha { get; private set; } = 1f;   // starts hidden
    public bool FadeOutComplete => _direction < 0 && _t >= Duration;

    public Transition(Texture2D pixel)
    {
        _pixel = pixel;
        FadeIn();
    }

    public void FadeIn() { _direction = 1; _t = 0f; Alpha = 1f; }
    public void FadeOut() { _direction = -1; _t = 0f; Alpha = 0f; }

    public void Update(float dt)
    {
        if (_direction == 0) return;
        _t += dt;
        float u = System.Math.Clamp(_t / Duration, 0f, 1f);
        Alpha = _direction > 0 ? (1f - u) : u;
        if (u >= 1f) _direction = 0;
    }

    public void Draw(SpriteBatch sb, int vpW, int vpH)
    {
        if (Alpha <= 0f) return;
        int a = (int)(Alpha * 255f);
        sb.Draw(_pixel, new Rectangle(0, 0, vpW, vpH), new Color(0, 0, 0, a));
    }
}
