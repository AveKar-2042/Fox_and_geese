using FoxAndGeese.Core;

namespace FoxAndGeese.Tests;

public sealed class GameStateTests
{
    [Theory]
    [InlineData(Side.Geese, Piece.Goose, 3, 3, 4, 3, Side.Fox)]
    [InlineData(Side.Fox, Piece.Fox, 4, 4, 4, 5, Side.Geese)]
    public void OrdinaryStepMovesOnlySelectedPieceAndPassesTurn(
        Side player, Piece piece, int fromRow, int fromColumn, int toRow, int toColumn, Side nextPlayer)
    {
        var pieces = new Dictionary<BoardPosition, Piece>(GameState.CreateInitial().Pieces);
        pieces.Remove(new BoardPosition(1, 3));
        var game = new GameState(pieces, player, 1);
        var move = new Move(new BoardPosition(fromRow, fromColumn), new BoardPosition(toRow, toColumn));

        MoveError result = game.TryStep(move, out GameState next);

        Assert.Equal(MoveError.None, result);
        Assert.Equal(nextPlayer, next.SideToMove);
        Assert.Equal(1, next.CapturedGeese);
        Assert.Equal(piece, next.Pieces[move.To]);
        Assert.False(next.Pieces.ContainsKey(move.From));
        Assert.Equal(pieces.Count, next.Pieces.Count);
        foreach (var (position, otherPiece) in pieces)
        {
            if (position != move.From)
            {
                Assert.Equal(otherPiece, next.Pieces[position]);
            }
        }
    }
}
