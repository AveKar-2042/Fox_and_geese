using FoxAndGeese.Core;

namespace FoxAndGeese.Console;

public static class MoveParser
{
    public static bool TryParse(string? input, out Move move)
    {
        move = default;
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        string[] squares = input.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (squares.Length != 2 ||
            !TryParseSquare(squares[0], out var from) ||
            !TryParseSquare(squares[1], out var to))
        {
            return false;
        }

        move = new Move(from, to);
        return true;
    }

    private static bool TryParseSquare(string square, out BoardPosition position)
    {
        position = default;
        if (square.Length != 2)
        {
            return false;
        }

        int column = char.ToUpperInvariant(square[0]) - 'A' + 1;
        int row = square[1] - '0';
        if (column < 1 || column > BoardGeometry.Size || row < 1 || row > BoardGeometry.Size)
        {
            return false;
        }

        position = new BoardPosition(row, column);
        return true;
    }
}
