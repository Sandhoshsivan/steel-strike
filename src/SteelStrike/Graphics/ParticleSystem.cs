using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SteelStrike.Graphics;

public sealed class ParticleSystem
{
    private struct Particle
    {
        public Vector2 Position;
        public Vector2 Velocity;
        public float Gravity;
        public Color Color;
        public float Life;
        public float MaxLife;
        public int Size;
    }

    private readonly List<Particle> _particles = new(256);
    private readonly Random _rng = new();
    private readonly Texture2D _pixel;

    public ParticleSystem(Texture2D pixel) => _pixel = pixel;

    public int Count => _particles.Count;

    public void Update(float dt)
    {
        for (int i = _particles.Count - 1; i >= 0; i--)
        {
            var p = _particles[i];
            p.Life -= dt;
            if (p.Life <= 0f) { _particles.RemoveAt(i); continue; }
            p.Velocity.Y += p.Gravity * dt;
            p.Position += p.Velocity * dt;
            _particles[i] = p;
        }
    }

    public void Draw(SpriteBatch sb)
    {
        foreach (var p in _particles)
        {
            float alpha = MathHelper.Clamp(p.Life / p.MaxLife, 0f, 1f);
            var c = p.Color * alpha;
            int s = System.Math.Max(1, p.Size);
            sb.Draw(_pixel, new Rectangle((int)p.Position.X - s / 2, (int)p.Position.Y - s / 2, s, s), c);
        }
    }

    public void EmitBurst(Vector2 position, int count, Color color, float speedMin = 60f, float speedMax = 160f,
        float life = 0.5f, float gravity = 300f, int size = 3)
    {
        for (int i = 0; i < count; i++)
        {
            float angle = (float)(_rng.NextDouble() * System.Math.PI * 2);
            float speed = (float)(speedMin + _rng.NextDouble() * (speedMax - speedMin));
            _particles.Add(new Particle
            {
                Position = position,
                Velocity = new Vector2((float)System.Math.Cos(angle), (float)System.Math.Sin(angle)) * speed,
                Gravity = gravity,
                Color = color,
                Life = life,
                MaxLife = life,
                Size = size,
            });
        }
    }

    public void EmitDust(Vector2 position, int count = 6)
        => EmitBurst(position, count, new Color(200, 200, 210), 30f, 90f, 0.35f, 120f, 2);

    public void EmitSparkle(Vector2 position, int count = 10)
        => EmitBurst(position, count, new Color(255, 230, 120), 60f, 180f, 0.6f, -60f, 3);

    public void EmitHit(Vector2 position, int count = 14)
        => EmitBurst(position, count, new Color(230, 70, 70), 120f, 260f, 0.5f, 200f, 3);
}
