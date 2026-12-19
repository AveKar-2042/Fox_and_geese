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

        if (game.SideToMove == Side.Fox)
        {
            return FoxMoves.GetLegalMoves(game).Count == 0 ? Side.Geese : null;
        }

        return GooseMoves.GetLegalMoves(game).Count == 0 ? Side.Fox : null;
    }
}
