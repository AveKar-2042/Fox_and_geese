using FoxAndGeese.Core;
using FoxAndGeese.Data;

namespace FoxAndGeese.Tests;

public sealed class SnapshotResultTests
{
    [Fact]
    public void UnfinishedGameHasNoResult()
    {
        var game = GameState.CreateInitial();
        var snapshot = GameSnapshotFactory.Create(Guid.NewGuid(), "Лена", "Иван",
            game.SideToMove, game.CapturedGeese, game.Pieces);

        Assert.Throws<InvalidOperationException>(() => MatchResult.FromSnapshot(snapshot));
    }

    [Fact]
    public void TrappedFoxGivesVictoryToGeesePlayer()
    {
        var pieces = new Dictionary<BoardPosition, Piece>
        {
            [new(7, 3)] = Piece.Fox,
            [new(7, 4)] = Piece.Goose,
            [new(7, 5)] = Piece.Goose,
            [new(6, 3)] = Piece.Goose,
            [new(5, 3)] = Piece.Goose,
            [new(3, 1)] = Piece.Goose,
            [new(3, 2)] = Piece.Goose
        };
        var id = Guid.NewGuid();
        var snapshot = GameSnapshotFactory.Create(id, "Лена", "Иван", Side.Fox, 7, pieces);

        var result = MatchResult.FromSnapshot(snapshot);

        Assert.Equal(id, result.GameId);
        Assert.Equal("Иван", result.WinnerName);
        Assert.Equal(Side.Geese, result.WinningSide);
    }
}
