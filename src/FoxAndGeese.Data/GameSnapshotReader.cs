using FoxAndGeese.Core;

namespace FoxAndGeese.Data;

public static class GameSnapshotReader
{
    public static GameState Restore(GameSnapshot snapshot)
    {
        var pieces = new Dictionary<BoardPosition, Piece>();
        foreach (SavedPiece saved in snapshot.Pieces)
        {
            BoardPosition position = ParseSquare(saved.Square);
            Piece piece = ParseSide(saved.Side) == Side.Fox ? Piece.Fox : Piece.Goose;
            if (!pieces.TryAdd(position, piece))
            {
                throw new InvalidDataException("На одной клетке указано несколько фигур.");
            }
        }

        return new GameState(pieces, ParseSide(snapshot.SideToMove), snapshot.CapturedGeese);
    }

    private static Side ParseSide(string side)
    {
        return side switch
        {
            "fox" => Side.Fox,
            "geese" => Side.Geese,
            _ => throw new InvalidDataException("Неизвестная сторона в сохранении.")
        };
    }

    private static BoardPosition ParseSquare(string square)
    {
        if (square is not { Length: 2 })
        {
            throw new InvalidDataException("Неверный формат координат.");
        }

        var position = new BoardPosition(square[1] - '0', square[0] - 'A' + 1);
        if (!BoardGeometry.IsPlayable(position))
        {
            throw new InvalidDataException("Клетка находится вне поля.");
        }

        return position;
    }
}
