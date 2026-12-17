namespace FoxAndGeese.Core;

public enum MoveError
{
    None,
    InvalidSource,
    EmptySource,
    OpponentPiece,
    InvalidDestination,
    OccupiedDestination,
    InvalidGooseMove,
    InvalidFoxStep,
    InvalidFoxJump,
    NoGooseToCapture
}

public static class MoveValidator
{
    public static MoveError CheckSource(GameState game, Move move)
    {
        if (!BoardGeometry.IsPlayable(move.From))
        {
            return MoveError.InvalidSource;
        }

        if (!game.Pieces.TryGetValue(move.From, out Piece piece))
        {
            return MoveError.EmptySource;
        }

        Piece expected = game.SideToMove == Side.Fox ? Piece.Fox : Piece.Goose;
        return piece == expected ? MoveError.None : MoveError.OpponentPiece;
    }

    public static MoveError CheckDestination(GameState game, Move move)
    {
        if (!BoardGeometry.IsPlayable(move.To))
        {
            return MoveError.InvalidDestination;
        }

        return game.Pieces.ContainsKey(move.To) ? MoveError.OccupiedDestination : MoveError.None;
    }

    public static MoveError CheckGooseMove(GameState game, Move move)
    {
        MoveError sourceError = CheckSource(game, move);
        if (sourceError != MoveError.None)
        {
            return sourceError;
        }

        if (game.SideToMove != Side.Geese)
        {
            return MoveError.InvalidGooseMove;
        }

        MoveError destinationError = CheckDestination(game, move);
        if (destinationError != MoveError.None)
        {
            return destinationError;
        }

        bool forward = move.To.Row == move.From.Row + 1 && move.To.Column == move.From.Column;
        return forward ? MoveError.None : MoveError.InvalidGooseMove;
    }

    public static MoveError CheckFoxStep(GameState game, Move move)
    {
        MoveError sourceError = CheckSource(game, move);
        if (sourceError != MoveError.None)
        {
            return sourceError;
        }

        if (game.SideToMove != Side.Fox)
        {
            return MoveError.InvalidFoxStep;
        }

        MoveError destinationError = CheckDestination(game, move);
        if (destinationError != MoveError.None)
        {
            return destinationError;
        }

        int rows = Math.Abs(move.To.Row - move.From.Row);
        int columns = Math.Abs(move.To.Column - move.From.Column);
        return rows + columns == 1 ? MoveError.None : MoveError.InvalidFoxStep;
    }

    public static MoveError CheckFoxJump(GameState game, Move move)
    {
        MoveError sourceError = CheckSource(game, move);
        if (sourceError != MoveError.None)
        {
            return sourceError;
        }

        if (game.SideToMove != Side.Fox)
        {
            return MoveError.InvalidFoxJump;
        }

        MoveError destinationError = CheckDestination(game, move);
        if (destinationError != MoveError.None)
        {
            return destinationError;
        }

        int rows = Math.Abs(move.To.Row - move.From.Row);
        int columns = Math.Abs(move.To.Column - move.From.Column);
        if ((rows, columns) is not ((2, 0) or (0, 2)))
        {
            return MoveError.InvalidFoxJump;
        }

        var middle = new BoardPosition(
            (move.From.Row + move.To.Row) / 2,
            (move.From.Column + move.To.Column) / 2);

        if (!game.Pieces.TryGetValue(middle, out Piece piece) || piece != Piece.Goose)
        {
            return MoveError.NoGooseToCapture;
        }

        return MoveError.None;
    }
}
