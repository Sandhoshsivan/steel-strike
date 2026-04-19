using Microsoft.Xna.Framework;
using SteelStrike.Levels;

namespace SteelStrike.Entities;

public enum BulletOwner { Player, Enemy }

public sealed class Bullet
{
    public Vector2 Position;
    public Vector2 Velocity;
    public float Life;
    public BulletOwner Owner;
    public int PlayerIndex;
    public bool Alive;
    public int Damage = 1;
    public int Size = 5;
    public Color Color = Color.White;

    public Rectangle Aabb => new((int)Position.X - Size / 2, (int)Position.Y - Size / 2, Size, Size);

    public void Update(TileGrid grid, float dt)
    {
        if (!Alive) return;
        Life -= dt;
        if (Life <= 0f) { Alive = false; return; }
        Position += Velocity * dt;
        int tx = (int)Position.X / grid.TileSize;
        int ty = (int)Position.Y / grid.TileSize;
        if (grid.IsSolid(tx, ty)) Alive = false;
    }
}

public sealed class BulletPool
{
    private readonly System.Collections.Generic.List<Bullet> _bullets;
    public System.Collections.Generic.IReadOnlyList<Bullet> Bullets => _bullets;

    public BulletPool(int capacity = 128)
    {
        _bullets = new System.Collections.Generic.List<Bullet>(capacity);
        for (int i = 0; i < capacity; i++) _bullets.Add(new Bullet());
    }

    public Bullet? Spawn(Vector2 origin, Vector2 velocity, BulletOwner owner, Color color, int playerIndex = 0, float life = 1.2f, int damage = 1, int size = 5)
    {
        foreach (var b in _bullets)
        {
            if (!b.Alive)
            {
                b.Position = origin;
                b.Velocity = velocity;
                b.Owner = owner;
                b.PlayerIndex = playerIndex;
                b.Life = life;
                b.Damage = damage;
                b.Size = size;
                b.Color = color;
                b.Alive = true;
                return b;
            }
        }
        return null;
    }

    public void Update(TileGrid grid, float dt)
    {
        foreach (var b in _bullets) b.Update(grid, dt);
    }

    public int CountAlive()
    {
        int n = 0;
        foreach (var b in _bullets) if (b.Alive) n++;
        return n;
    }
}
