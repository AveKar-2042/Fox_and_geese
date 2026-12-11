using FoxAndGeese.Core;

namespace FoxAndGeese.Data;

public static class GameSnapshotFactory
{
    public static GameSnapshot Create(
        Guid gameId,
        string foxPlayerName,
        string geesePlayerName,
        Side sideToMove,
        int capturedGeese,
        IReadOnlyDictionary<BoardPosition, Piece> pieces)
    {
        var savedPieces = new List<SavedPiece>();
        foreach (var (position, piece) in pieces)
        {
            Side side = piece switch
            {
                Piece.Fox => Side.Fox,
                Piece.Goose => Side.Geese,
                _ => throw new ArgumentOutOfRangeException(nameof(pieces), piece, "Unknown piece.")
            };

            char column = (char)('A' + position.Column - 1);
            savedPieces.Add(new SavedPiece
            {
                Square = FormattableString.Invariant($"{column}{position.Row}"),
                Side = GetSideName(side)
            });
        }

        return new GameSnapshot
        {
            Version = GameSnapshot.CurrentVersion,
            GameId = gameId,
            FoxPlayerName = foxPlayerName,
            GeesePlayerName = geesePlayerName,
            SideToMove = GetSideName(sideToMove),
            CapturedGeese = capturedGeese,
            Pieces = savedPieces.ToArray()
        };
    }

    private static string GetSideName(Side side)
    {
        return side switch
        {
            Side.Fox => "fox",
            Side.Geese => "geese",
            _ => throw new ArgumentOutOfRangeException(nameof(side), side, "Unknown side.")
        };
    }
}
