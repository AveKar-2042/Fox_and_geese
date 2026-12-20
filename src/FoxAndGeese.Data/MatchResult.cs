using FoxAndGeese.Core;

namespace FoxAndGeese.Data;

public sealed record MatchResult(Guid GameId, string WinnerName, Side WinningSide)
{
    public static MatchResult FromSnapshot(GameSnapshot snapshot)
    {
        GameState game = GameSnapshotReader.Restore(snapshot);
        Side winner = GameResult.GetWinner(game)
            ?? throw new InvalidOperationException("Партия ещё не завершена.");

        string name = winner == Side.Fox ? snapshot.FoxPlayerName : snapshot.GeesePlayerName;
        return new MatchResult(snapshot.GameId, name, winner);
    }
}
