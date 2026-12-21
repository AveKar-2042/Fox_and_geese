using FoxAndGeese.Core;

namespace FoxAndGeese.Tests;

public sealed class MoveListTests
{
    [Fact]
    public void ListedMovesMatchAcceptedMovesBeforeAndAfterCapture()
    {
        var start = GameState.CreateInitial();
        CheckMoves(start);

        Assert.Equal(MoveError.None, start.TryStep(new Move(new(3, 3), new(4, 3)), out var foxTurn));
        CheckMoves(foxTurn);

        Assert.Equal(MoveError.None, foxTurn.TryStep(new Move(new(4, 4), new(4, 2)), out var afterJump));
        CheckMoves(afterJump);
    }

    private static void CheckMoves(GameState game)
    {
        var moves = game.SideToMove == Side.Fox
            ? FoxMoves.GetLegalMoves(game)
            : GooseMoves.GetLegalMoves(game);
        Assert.Equal(moves.Count, moves.Distinct().Count());

        foreach (var from in game.Pieces.Keys)
        {
            for (int row = 1; row <= BoardGeometry.Size; row++)
            {
                for (int column = 1; column <= BoardGeometry.Size; column++)
                {
                    var move = new Move(from, new BoardPosition(row, column));
                    bool accepted = game.TryStep(move, out _) == MoveError.None;
                    Assert.True(accepted == moves.Contains(move), $"Расхождение для хода {move}");
                }
            }
        }
    }
}
