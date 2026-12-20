using VisitedTraderTeleport;
using Xunit;

namespace VisitedTraderTeleport.Tests;

public class CoordinateLettersTests
{
    // The expected letters are the game's: ValueDisplayFormatters.WorldPosLongitude and
    // WorldPosLatitude print E for x >= 0 and N for z >= 0.
    [Theory]
    [InlineData(891, "vtt_coord_east")]
    [InlineData(0, "vtt_coord_east")]
    [InlineData(-1, "vtt_coord_west")]
    [InlineData(-891, "vtt_coord_west")]
    public void GetEastWestKey_MatchesTheGame(int x, string expected)
    {
        Assert.Equal(expected, CoordinateLetters.GetEastWestKey(x));
    }

    [Theory]
    [InlineData(1063, "vtt_coord_north")]
    [InlineData(0, "vtt_coord_north")]
    [InlineData(-1, "vtt_coord_south")]
    [InlineData(-1063, "vtt_coord_south")]
    public void GetNorthSouthKey_MatchesTheGame(int z, string expected)
    {
        Assert.Equal(expected, CoordinateLetters.GetNorthSouthKey(z));
    }
}
