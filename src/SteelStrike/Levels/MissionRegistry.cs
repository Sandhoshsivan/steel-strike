namespace SteelStrike.Levels;

/// <summary>
/// Level registry. Symbols (see AsciiLevelLoader):
///   '#' solid  '=' one-way crate  '^' barbed wire (spike)
///   'S' spawn  'G' goal           'c' checkpoint
///   'e' grunt  't' prone-shooter  'f' (unused here — kept for compat)
///   '*' heavy MG pickup  'h' grenade pack  '$' bonus pickup  'B' boss-tank spawn
/// </summary>
public static class MissionRegistry
{
    public static readonly string[] MissionIds = { "M1_DesertDeploy" };

    public static Level Load(string id) => id switch
    {
        "M1_DesertDeploy" => AsciiLevelLoader.Load(id, _m1),
        _ => throw new System.ArgumentException($"Unknown mission id: {id}"),
    };

    // ~80 columns wide, desert ambush mission. 'B' spawns the boss at the end.
    private const string _m1 = @"
..................................................................................
..................................................................................
..................................................................................
..................................................................................
..........................................*......................h...............
..........................................###...............................$....
..........................................................====...................
.........................t..........e......................................B.....
.......S..........e.................#.................e......................c..G
######..#######..###....t...##..###################....==..###################....
######..########.###.########..####################....####.###################....
##################^^^^############..###########^^^^^^^############################
";
}
