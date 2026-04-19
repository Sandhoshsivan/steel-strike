using Microsoft.Xna.Framework;

namespace SteelStrike.Core;

public sealed class Camera2D
{
    public Vector2 Position;
    public float Zoom = 1f;
    public float Rotation;
    public Rectangle? Bounds;          // World-space bounds the camera must stay within
    public Vector2 ViewportSize;

    public Matrix GetViewMatrix()
    {
        return Matrix.CreateTranslation(-Position.X, -Position.Y, 0f)
             * Matrix.CreateRotationZ(Rotation)
             * Matrix.CreateScale(Zoom, Zoom, 1f)
             * Matrix.CreateTranslation(ViewportSize.X * 0.5f, ViewportSize.Y * 0.5f, 0f);
    }

    public void Follow(Vector2 target, float lerp = 0.12f)
    {
        Position = Vector2.Lerp(Position, target, lerp);
        if (Bounds is { } b) ClampToBounds(b);
    }

    private void ClampToBounds(Rectangle b)
    {
        float halfW = ViewportSize.X * 0.5f / Zoom;
        float halfH = ViewportSize.Y * 0.5f / Zoom;
        Position.X = MathHelper.Clamp(Position.X, b.Left + halfW, b.Right - halfW);
        Position.Y = MathHelper.Clamp(Position.Y, b.Top + halfH, b.Bottom - halfH);
    }
}
