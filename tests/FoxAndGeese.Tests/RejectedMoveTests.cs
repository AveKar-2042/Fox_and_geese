using FoxAndGeese.Core;

namespace FoxAndGeese.Tests;

public sealed class RejectedMoveTests
{
    [Theory]
    [InlineData(Side.Geese, 3, 3, 5, 3, MoveError.InvalidGooseMove)]
    [InlineData(Side.Geese, 4, 4, 4, 5, MoveError.OpponentPiece)]
    [InlineData(Side.Fox, 4, 4, 4, 6, MoveError.NoGooseToCapture)]
    [InlineData(Side.Fox, 4, 4, 2, 4, MoveError.OccupiedDestination)]
    public void RejectedMovePreservesPositionTurnAndCaptures(
        Side turn, int row, int column, int targetRow, int targetColumn, MoveError expected)
    {
        var before = new Dictionary<BoardPosition, Piece>(GameState.CreateInitial().Pieces);
        before.Remove(new BoardPosition(1, 3));
        var game = new GameState(before, turn, 1);
        var move = new Move(new(row, column), new(targetRow, targetColumn));

        MoveError error = game.TryStep(move, out GameState next);

        Assert.Equal(expected, error);
        foreach (var state in new[] { game, next })
        {
            Assert.Equal(turn, state.SideToMove);
            Assert.Equal(1, state.CapturedGeese);
            Assert.Equal(before, state.Pieces);
        }
    }
}
