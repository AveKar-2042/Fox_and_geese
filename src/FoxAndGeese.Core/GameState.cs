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

    public MoveError TryStep(Move move, out GameState next)
    {
        MoveError error = SideToMove == Side.Geese
            ? MoveValidator.CheckGooseMove(this, move)
            : MoveValidator.CheckFoxStep(this, move);

        bool jump = error == MoveError.InvalidFoxStep &&
            (Math.Abs(move.To.Row - move.From.Row) == 2 ||
             Math.Abs(move.To.Column - move.From.Column) == 2);
        if (jump)
        {
            error = MoveValidator.CheckFoxJump(this, move);
        }

        if (error != MoveError.None)
        {
            next = this;
            return error;
        }

        var pieces = new Dictionary<BoardPosition, Piece>(Pieces);
        pieces.Remove(move.From);
        pieces.Add(move.To, Pieces[move.From]);
        int captures = CapturedGeese;
        if (jump)
        {
            var middle = new BoardPosition(
                (move.From.Row + move.To.Row) / 2,
                (move.From.Column + move.To.Column) / 2);
            pieces.Remove(middle);
            captures++;
        }

        Side nextSide = SideToMove == Side.Geese ? Side.Fox : Side.Geese;
        next = new GameState(pieces, nextSide, captures);
        return MoveError.None;
    }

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
