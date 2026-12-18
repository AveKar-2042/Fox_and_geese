namespace FoxAndGeese.Core;

public static class GameResult
{
    private const int CapturesToWin = 8;

    public static Side? GetWinner(GameState game)
    {
        if (game.CapturedGeese >= CapturesToWin)
        {
            return Side.Fox;
        }

        Piece activePiece = game.SideToMove == Side.Fox ? Piece.Fox : Piece.Goose;
        foreach (var (position, piece) in game.Pieces)
        {
            if (piece == activePiece && CanMove(game, position))
            {
                return null;
            }
        }

        return game.SideToMove == Side.Fox ? Side.Geese : Side.Fox;
    }

    private static bool CanMove(GameState game, BoardPosition from)
    {
        for (int row = 1; row <= BoardGeometry.Size; row++)
        {
            for (int column = 1; column <= BoardGeometry.Size; column++)
            {
                var move = new Move(from, new BoardPosition(row, column));
                if (game.SideToMove == Side.Geese)
                {
                    if (MoveValidator.CheckGooseMove(game, move) == MoveError.None)
                    {
                        return true;
                    }
                }
                else if (MoveValidator.CheckFoxStep(game, move) == MoveError.None ||
                         MoveValidator.CheckFoxJump(game, move) == MoveError.None)
                {
                    return true;
                }
            }
        }

        return false;
    }
}
