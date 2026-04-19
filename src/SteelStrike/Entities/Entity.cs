using Microsoft.Xna.Framework;

namespace SteelStrike.Entities;

public abstract class Entity
{
    public Vector2 Position;
    public Vector2 Velocity;
    public Point Size;          // AABB size in pixels
    public bool Alive = true;
    public int Facing = 1;      // +1 right, -1 left

    public Rectangle Aabb => new((int)Position.X - Size.X / 2, (int)Position.Y - Size.Y, Size.X, Size.Y);

    protected void SetAabbPosition(Rectangle r)
    {
        Position.X = r.X + Size.X / 2;
        Position.Y = r.Y + Size.Y;
    }
}
