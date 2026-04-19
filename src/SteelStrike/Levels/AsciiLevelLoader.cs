using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace SteelStrike.Levels;

/// <summary>
/// Loads a Level from an ASCII map. Simple, human-readable, source-controllable.
/// Symbol legend:
///   '.'  Empty   '#'  Solid (sandbag)   '='  One-way crate   '^'  Barbed wire
///   'S'  Spawn   'G'  Goal               'c'  Checkpoint
///   'e'  Rebel grunt   't'  Prone shooter   'B'  Boss tank spawn
///   '*'  Heavy MG pickup   's'  Shotgun   'r'  Rocket   'f'  Flame
///   'h'  Grenade pack     '$'  Bonus (score)
/// </summary>
public static class AsciiLevelLoader
{
    public static Level Load(string name, string ascii, int tileSize = 32)
    {
        var rows = ascii.Replace("\r\n", "\n").Split('\n');
        int height = rows.Length;
        int width = 0;
        foreach (var r in rows) if (r.Length > width) width = r.Length;
        if (width == 0 || height == 0) throw new ArgumentException("Empty level", nameof(ascii));

        var grid = new TileGrid(width, height, tileSize);
        Vector2? spawn = null;
        Vector2? goal = null;
        var checkpoints = new List<Vector2>();
        var entitySpawns = new List<EntitySpawn>();

        for (int y = 0; y < height; y++)
        {
            var row = rows[y];
            for (int x = 0; x < row.Length; x++)
            {
                char c = row[x];
                var worldCenter = new Vector2(x * tileSize + tileSize / 2f, (y + 1) * tileSize);
                switch (c)
                {
                    case '#': grid.Set(x, y, TileKind.Solid); break;
                    case '=': grid.Set(x, y, TileKind.OneWay); break;
                    case '^': grid.Set(x, y, TileKind.Spike); break;
                    case 'S': spawn = worldCenter; break;
                    case 'G': goal = worldCenter; break;
                    case 'c': checkpoints.Add(worldCenter); break;
                    case 'e': entitySpawns.Add(new EntitySpawn(EntityKind.RebelGrunt, worldCenter)); break;
                    case 't': entitySpawns.Add(new EntitySpawn(EntityKind.ProneShooter, worldCenter)); break;
                    case 'B': entitySpawns.Add(new EntitySpawn(EntityKind.BossTank, worldCenter)); break;
                    case '*': entitySpawns.Add(new EntitySpawn(EntityKind.PickupHeavyMG, worldCenter)); break;
                    case 's': entitySpawns.Add(new EntitySpawn(EntityKind.PickupShotgun, worldCenter)); break;
                    case 'r': entitySpawns.Add(new EntitySpawn(EntityKind.PickupRocket, worldCenter)); break;
                    case 'f': entitySpawns.Add(new EntitySpawn(EntityKind.PickupFlame, worldCenter)); break;
                    case 'h': entitySpawns.Add(new EntitySpawn(EntityKind.PickupGrenades, worldCenter)); break;
                    case '$': entitySpawns.Add(new EntitySpawn(EntityKind.PickupBonus, worldCenter)); break;
                    case ' ':
                    case '.':
                        break;
                    default:
                        throw new FormatException($"Unknown map symbol '{c}' at ({x},{y}) in level '{name}'");
                }
            }
        }

        if (spawn is null) throw new FormatException($"Level '{name}' has no 'S' spawn");
        if (goal is null) throw new FormatException($"Level '{name}' has no 'G' goal");

        return new Level(name, grid, spawn.Value, goal.Value, checkpoints, entitySpawns);
    }
}
