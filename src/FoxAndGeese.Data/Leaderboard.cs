namespace FoxAndGeese.Data;

public static class Leaderboard
{
    public static IReadOnlyList<(string Name, int Wins)> GetRanking(IEnumerable<MatchResult> results)
    {
        return results
            .GroupBy(result => result.WinnerName.Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(group => (Name: group.Key, Wins: group.Count()))
            .OrderByDescending(player => player.Wins)
            .ThenBy(player => player.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
