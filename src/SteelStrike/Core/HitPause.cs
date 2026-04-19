namespace SteelStrike.Core;

/// <summary>
/// Freeze-frame effect. While active, physics/entity updates should be skipped (use IsFrozen check).
/// Typical values: 0.05-0.08s on small hits, 0.1-0.15s on kills.
/// </summary>
public sealed class HitPause
{
    private float _timer;

    public bool IsFrozen => _timer > 0f;

    public void Freeze(float seconds)
    {
        if (seconds > _timer) _timer = seconds;
    }

    public void Update(float dt)
    {
        if (_timer > 0f) _timer -= dt;
    }
}
