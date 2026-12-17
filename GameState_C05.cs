using System.Collections.ObjectModel;

namespace FoxAndGeese.Core;

public sealed class GameState
{
    public GameState(IReadOnlyDictionary<BoardPosition, Piece> pieces, Side sideToMove, int capturedGeese)
    {
        Pieces = new ReadOnlyDictionary<BoardPosition, Piece>(new Dictionary<BoardPosition, Piece>(pieces));
        SideToMove = sideToMove;
        CapturedGeese = capturedGeese;
    }

    public IReadOnlyDictionary<BoardPosition, Piece> Pieces { get; }
    public Side SideToMove { get; }
    public int CapturedGeese { get; }

    public static GameState CreateInitial()
    {
        const int lastGooseRow = 3;
        var pieces = new Dictionary<BoardPosition, Piece>();

        for (int row = 1; row <= lastGooseRow; row++)
        {
            for (int column = 1; column <= BoardGeometry.Size; column++)
            {
                var position = new BoardPosition(row, column);
                if (BoardGeometry.IsPlayable(position))
                {
                    pieces.Add(position, Piece.Goose);
                }
            }
        }

        int center = (BoardGeometry.Size + 1) / 2;
        pieces.Add(new BoardPosition(center, center), Piece.Fox);
        return new GameState(pieces, Side.Geese, 0);
    }
}
