namespace FoxAndGeese.Core;

public enum MoveError
{
    None,
    InvalidSource,
    EmptySource,
    OpponentPiece,
    InvalidDestination,
    OccupiedDestination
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
}
