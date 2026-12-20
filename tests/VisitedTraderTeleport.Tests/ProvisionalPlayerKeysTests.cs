using System.Collections.Generic;
using VisitedTraderTeleport;
using Xunit;

namespace VisitedTraderTeleport.Tests;

public class ProvisionalPlayerKeysTests
{
    private const string Account = "EOS_0123456789abcdef";

    [Theory]
    [InlineData("belongs:171", true)]
    [InlineData("entity:171", true)]
    [InlineData(Account, false)]
    [InlineData("Steam_1", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsProvisional_OnlyForEntityIdKeys(string key, bool expected)
    {
        Assert.Equal(expected, ProvisionalPlayerKeys.IsProvisional(key));
    }

    [Fact]
    public void Adopt_MovesFirstSessionVisitsToTheAccount()
    {
        var database = new VisitedTraderDatabase();
        database.VisitsByPlayer["belongs:171"] = new HashSet<string> { "a", "b" };

        Assert.Equal(1, ProvisionalPlayerKeys.Adopt(database, Account));
        Assert.Equal(new HashSet<string> { "a", "b" }, database.VisitsByPlayer[Account]);
        Assert.Single(database.VisitsByPlayer);
    }

    [Fact]
    public void Adopt_MergesWithVisitsRecordedSince_AndLeavesOtherPlayersAlone()
    {
        var database = new VisitedTraderDatabase();
        database.VisitsByPlayer["belongs:171"] = new HashSet<string> { "a", "b" };
        database.VisitsByPlayer["entity:9"] = new HashSet<string> { "c" };
        database.VisitsByPlayer[Account] = new HashSet<string> { "b", "d" };
        database.VisitsByPlayer["EOS_other"] = new HashSet<string> { "x" };

        Assert.Equal(2, ProvisionalPlayerKeys.Adopt(database, Account));
        Assert.Equal(new HashSet<string> { "a", "b", "c", "d" }, database.VisitsByPlayer[Account]);
        Assert.Equal(new HashSet<string> { "x" }, database.VisitsByPlayer["EOS_other"]);
        Assert.Equal(2, database.VisitsByPlayer.Count);
    }

    [Theory]
    [InlineData("belongs:171")]
    [InlineData("")]
    [InlineData(null)]
    public void Adopt_DoesNothingWithoutAnAccountKey(string playerKey)
    {
        var database = new VisitedTraderDatabase();
        database.VisitsByPlayer["belongs:171"] = new HashSet<string> { "a" };

        Assert.Equal(0, ProvisionalPlayerKeys.Adopt(database, playerKey));
        Assert.Single(database.VisitsByPlayer["belongs:171"]);
    }

    [Fact]
    public void Adopt_DoesNothingWhenThereIsNothingProvisional()
    {
        var database = new VisitedTraderDatabase();

        Assert.Equal(0, ProvisionalPlayerKeys.Adopt(database, Account));
        Assert.Empty(database.VisitsByPlayer);
    }
}
