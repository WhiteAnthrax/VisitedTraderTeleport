namespace VisitedTraderTeleport;

/// <summary>
/// Which compass letter goes with a world coordinate, the way the game's own map reads:
/// positive X is east and positive Z is north.
/// </summary>
internal static class CoordinateLetters
{
    public static string GetEastWestKey(int x)
    {
        return x >= 0 ? "vtt_coord_east" : "vtt_coord_west";
    }

    public static string GetNorthSouthKey(int z)
    {
        return z >= 0 ? "vtt_coord_north" : "vtt_coord_south";
    }
}
