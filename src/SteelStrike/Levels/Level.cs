using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace SteelStrike.Levels;

public sealed class Level
{
    public string Name { get; }
    public TileGrid Grid { get; }
    public Vector2 Spawn { get; }
    public Vector2 Goal { get; }
    public IReadOnlyList<Vector2> Checkpoints { get; }
    public IReadOnlyList<EntitySpawn> EntitySpawns { get; }

    public Rectangle WorldBounds => Grid.WorldBounds;

    public Level(string name, TileGrid grid, Vector2 spawn, Vector2 goal,
                 IReadOnlyList<Vector2> checkpoints, IReadOnlyList<EntitySpawn> entitySpawns)
    {
        Name = name;
        Grid = grid;
        Spawn = spawn;
        Goal = goal;
        Checkpoints = checkpoints;
        EntitySpawns = entitySpawns;
    }
}

public enum EntityKind
{
    RebelGrunt,
    ProneShooter,
    BossTank,
    PickupHeavyMG,
    PickupShotgun,
    PickupRocket,
    PickupFlame,
    PickupGrenades,
    PickupBonus,
}

public readonly record struct EntitySpawn(EntityKind Kind, Vector2 Position);
