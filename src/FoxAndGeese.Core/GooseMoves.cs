namespace FoxAndGeese.Core;

public static class GooseMoves
{
    public static IReadOnlyList<Move> GetLegalMoves(GameState game)
    {
        var moves = new List<Move>();
        if (game.SideToMove != Side.Geese)
        {
            return moves;
        }

        foreach (var (from, piece) in game.Pieces)
        {
            if (piece != Piece.Goose)
            {
                continue;
            }

            var to = new BoardPosition(from.Row + 1, from.Column);
            var move = new Move(from, to);
            if (MoveValidator.CheckGooseMove(game, move) == MoveError.None)
            {
                moves.Add(move);
            }
        }

        return moves;
    }
}
