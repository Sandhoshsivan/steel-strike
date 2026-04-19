using System;
using Microsoft.Xna.Framework;

namespace SteelStrike.Graphics;

public sealed class ScreenShake
{
    private readonly Random _rng = new();
    private float _magnitude;
    private float _duration;
    private float _timer;

    public Vector2 Offset { get; private set; }

    public void Add(float magnitude, float duration)
    {
        if (magnitude > _magnitude) _magnitude = magnitude;
        if (duration > _timer) { _timer = duration; _duration = duration; }
    }

    public void Update(float dt)
    {
        if (_timer <= 0f)
        {
            Offset = Vector2.Zero;
            _magnitude = 0f;
            return;
        }
        _timer -= dt;
        float falloff = MathHelper.Clamp(_timer / System.Math.Max(_duration, 0.0001f), 0f, 1f);
        Offset = new Vector2(
            (float)(_rng.NextDouble() * 2 - 1) * _magnitude * falloff,
            (float)(_rng.NextDouble() * 2 - 1) * _magnitude * falloff);
    }
}
