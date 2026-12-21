using FoxAndGeese.Core;
using FoxAndGeese.Data;

namespace FoxAndGeese.Tests;

public sealed class LeaderboardTests
{
    [Fact]
    public void WinsCountForBothSidesRegardlessOfCaseAndSpaces()
    {
        MatchResult[] results =
        [
            new(Guid.NewGuid(), "Иван", Side.Fox),
            new(Guid.NewGuid(), "Лена", Side.Geese),
            new(Guid.NewGuid(), " лена ", Side.Fox)
        ];

        var ranking = Leaderboard.GetRanking(results);

        Assert.Equal(2, ranking.Count);
        Assert.Equal(("Лена", 2), ranking[0]);
        Assert.Equal(("Иван", 1), ranking[1]);
    }

    [Fact]
    public void EqualScoresAreSortedByName()
    {
        MatchResult[] results =
        [
            new(Guid.NewGuid(), "Борис", Side.Geese),
            new(Guid.NewGuid(), "Анна", Side.Fox)
        ];

        var ranking = Leaderboard.GetRanking(results);

        Assert.Equal("Анна", ranking[0].Name);
        Assert.Equal("Борис", ranking[1].Name);
    }
}
