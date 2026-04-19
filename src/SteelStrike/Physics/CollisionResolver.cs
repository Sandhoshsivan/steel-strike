using Microsoft.Xna.Framework;
using SteelStrike.Levels;

namespace SteelStrike.Physics;

/// <summary>
/// Classic platformer collision: move X then Y, axis-independent, AABB vs tile grid.
/// This is the "Celeste / Towerfall" approach — readable, bug-resistant, good feel.
/// </summary>
public static class CollisionResolver
{
    /// <summary>
    /// Result of a move attempt on one axis.
    /// </summary>
    public readonly record struct MoveResult(Rectangle NewAabb, bool HitPositive, bool HitNegative)
    {
        public bool HitAny => HitPositive || HitNegative;
    }

    public static MoveResult MoveX(Rectangle aabb, float dx, TileGrid grid)
    {
        int step = (int)System.Math.Round(dx);
        if (step == 0) return new MoveResult(aabb, false, false);

        int sign = System.Math.Sign(step);
        int remaining = System.Math.Abs(step);
        bool hitPos = false, hitNeg = false;

        while (remaining > 0)
        {
            var next = aabb;
            next.X += sign;
            if (CollidesWithSolid(next, grid))
            {
                if (sign > 0) hitPos = true; else hitNeg = true;
                break;
            }
            aabb = next;
            remaining--;
        }

        return new MoveResult(aabb, hitPos, hitNeg);
    }

    public static MoveResult MoveY(Rectangle aabb, float dy, TileGrid grid, bool dropThroughOneWay = false)
    {
        int step = (int)System.Math.Round(dy);
        if (step == 0) return new MoveResult(aabb, false, false);

        int sign = System.Math.Sign(step);
        int remaining = System.Math.Abs(step);
        bool hitPos = false, hitNeg = false;

        while (remaining > 0)
        {
            var next = aabb;
            next.Y += sign;
            bool collides = CollidesWithSolid(next, grid);

            // One-way platforms: only block when moving down AND feet were above the tile top last frame.
            if (!collides && sign > 0 && !dropThroughOneWay)
            {
                collides = CollidesWithOneWayFromAbove(aabb, next, grid);
            }

            if (collides)
            {
                if (sign > 0) hitPos = true; else hitNeg = true;
                break;
            }
            aabb = next;
            remaining--;
        }

        return new MoveResult(aabb, hitPos, hitNeg);
    }

    public static bool IsGrounded(Rectangle aabb, TileGrid grid)
    {
        var probe = aabb;
        probe.Y += 1;
        if (CollidesWithSolid(probe, grid)) return true;
        return CollidesWithOneWayFromAbove(aabb, probe, grid);
    }

    public static bool TouchesCeiling(Rectangle aabb, TileGrid grid)
    {
        var probe = aabb;
        probe.Y -= 1;
        return CollidesWithSolid(probe, grid);
    }

    private static bool CollidesWithSolid(Rectangle aabb, TileGrid grid)
    {
        foreach (var (_, kind) in grid.OverlappingTiles(aabb))
        {
            if (kind == TileKind.Solid) return true;
        }
        return false;
    }

    private static bool CollidesWithOneWayFromAbove(Rectangle prev, Rectangle next, TileGrid grid)
    {
        foreach (var (rect, kind) in grid.OverlappingTiles(next))
        {
            if (kind != TileKind.OneWay) continue;
            // Feet fully above tile top in the previous frame, overlapping now → block.
            if (prev.Bottom <= rect.Top) return true;
        }
        return false;
    }

    public static bool TouchesSpike(Rectangle aabb, TileGrid grid)
    {
        foreach (var (_, kind) in grid.OverlappingTiles(aabb))
        {
            if (kind == TileKind.Spike) return true;
        }
        return false;
    }
}
