using FoxAndGeese.Core;

namespace FoxAndGeese.Tests;

public sealed class FoxJumpTests
{
    [Theory]
    [InlineData(-1, 0)]
    [InlineData(1, 0)]
    [InlineData(0, -1)]
    [InlineData(0, 1)]
    public void JumpRemovesOnlyTheGooseInTheMiddle(int rowStep, int columnStep)
    {
        var start = new BoardPosition(4, 4);
        var middle = new BoardPosition(4 + rowStep, 4 + columnStep);
        var end = new BoardPosition(4 + 2 * rowStep, 4 + 2 * columnStep);
        var other = new BoardPosition(3, 3);
        var pieces = new Dictionary<BoardPosition, Piece>
        {
            [start] = Piece.Fox,
            [middle] = Piece.Goose,
            [other] = Piece.Goose
        };
        var game = new GameState(pieces, Side.Fox, 2);

        var error = game.TryStep(new Move(start, end), out var next);

        Assert.Equal(MoveError.None, error);
        Assert.Equal(3, next.CapturedGeese);
        Assert.Equal(Side.Geese, next.SideToMove);
        Assert.False(next.Pieces.ContainsKey(start));
        Assert.False(next.Pieces.ContainsKey(middle));
        Assert.Equal(Piece.Fox, next.Pieces[end]);
        Assert.Equal(Piece.Goose, next.Pieces[other]);
        Assert.Equal(Piece.Goose, game.Pieces[middle]);
        Assert.Equal(Piece.Fox, game.Pieces[start]);
    }
}
