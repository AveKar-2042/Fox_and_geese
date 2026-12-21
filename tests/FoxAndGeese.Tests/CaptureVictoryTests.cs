using FoxAndGeese.Core;

namespace FoxAndGeese.Tests;

public sealed class CaptureVictoryTests
{
    [Theory]
    [InlineData(6, null)]
    [InlineData(7, Side.Fox)]
    public void CaptureWinsOnlyWhenItIsTheEighth(int before, Side? expectedWinner)
    {
        var pieces = new Dictionary<BoardPosition, Piece>
        {
            [new(4, 4)] = Piece.Fox,
            [new(4, 3)] = Piece.Goose,
            [new(3, 1)] = Piece.Goose,
            [new(3, 2)] = Piece.Goose,
            [new(3, 5)] = Piece.Goose,
            [new(3, 6)] = Piece.Goose,
            [new(3, 7)] = Piece.Goose
        };
        if (before == 6)
        {
            pieces.Add(new BoardPosition(2, 3), Piece.Goose);
        }

        var game = new GameState(pieces, Side.Fox, before);
        var jump = new Move(new(4, 4), new(4, 2));

        Assert.Equal(MoveError.None, game.TryStep(jump, out var next));
        Assert.Equal(before + 1, next.CapturedGeese);
        Assert.Equal(expectedWinner, GameResult.GetWinner(next));
    }
}
