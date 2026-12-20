using FoxAndGeese.Core;

namespace FoxAndGeese.Tests;

public sealed class LegalMovesTests
{
    [Fact]
    public void GeeseCanOnlyAdvanceIntoFreeSquares()
    {
        var pieces = new Dictionary<BoardPosition, Piece>
        {
            [new(4, 4)] = Piece.Fox,
            [new(3, 4)] = Piece.Goose,
            [new(3, 3)] = Piece.Goose,
            [new(2, 3)] = Piece.Goose
        };
        var game = new GameState(pieces, Side.Geese, 0);

        Assert.Equal(new Move(new(3, 3), new(4, 3)), Assert.Single(GooseMoves.GetLegalMoves(game)));
        Assert.Empty(FoxMoves.GetLegalMoves(game));
    }

    [Fact]
    public void FoxCanJumpOverGooseButCannotLandOnIt()
    {
        var pieces = new Dictionary<BoardPosition, Piece>
        {
            [new(4, 4)] = Piece.Fox,
            [new(4, 3)] = Piece.Goose
        };
        var game = new GameState(pieces, Side.Fox, 0);
        var moves = FoxMoves.GetLegalMoves(game);

        Assert.Contains(new Move(new(4, 4), new(4, 2)), moves);
        Assert.DoesNotContain(new Move(new(4, 4), new(4, 3)), moves);
        Assert.DoesNotContain(new Move(new(4, 4), new(4, 6)), moves);
        Assert.Empty(GooseMoves.GetLegalMoves(game));
    }
}
