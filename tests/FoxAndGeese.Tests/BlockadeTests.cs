using FoxAndGeese.Core;

namespace FoxAndGeese.Tests;

public sealed class BlockadeTests
{
    [Theory]
    [InlineData(true, Side.Geese)]
    [InlineData(false, null)]
    public void FoxCanEscapeIfLandingSquareIsFree(bool blocked, Side? expected)
    {
        var pieces = new Dictionary<BoardPosition, Piece>
        {
            [new(7, 3)] = Piece.Fox,
            [new(7, 4)] = Piece.Goose,
            [new(6, 3)] = Piece.Goose,
            [new(5, 3)] = Piece.Goose,
            [new(3, 1)] = Piece.Goose,
            [new(3, 2)] = Piece.Goose,
            [new(3, 3)] = Piece.Goose
        };
        pieces.Add(blocked ? new BoardPosition(7, 5) : new BoardPosition(6, 5), Piece.Goose);

        var game = new GameState(pieces, Side.Fox, 6);
        Assert.Equal(expected, GameResult.GetWinner(game));
    }
}
