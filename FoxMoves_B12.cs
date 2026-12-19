namespace FoxAndGeese.Core;

public static class FoxMoves
{
    public static IReadOnlyList<Move> GetLegalMoves(GameState game)
    {
        var moves = new List<Move>();
        if (game.SideToMove != Side.Fox)
        {
            return moves;
        }

        BoardPosition from = game.Pieces.Single(entry => entry.Value == Piece.Fox).Key;
        for (int row = 1; row <= BoardGeometry.Size; row++)
        {
            for (int column = 1; column <= BoardGeometry.Size; column++)
            {
                var move = new Move(from, new BoardPosition(row, column));
                if (MoveValidator.CheckFoxStep(game, move) == MoveError.None ||
                    MoveValidator.CheckFoxJump(game, move) == MoveError.None)
                {
                    moves.Add(move);
                }
            }
        }

        return moves;
    }
}
