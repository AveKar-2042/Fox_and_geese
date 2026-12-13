using FoxAndGeese.Core;

namespace FoxAndGeese.Console;

public static class BoardRenderer
{
    public static void Draw(TextWriter output, GameState game)
    {
        output.WriteLine("  A B C D E F G");
        for (int row = 1; row <= BoardGeometry.Size; row++)
        {
            var cells = new char[BoardGeometry.Size];
            for (int column = 1; column <= BoardGeometry.Size; column++)
            {
                var position = new BoardPosition(row, column);
                cells[column - 1] = GetSymbol(game, position);
            }

            output.WriteLine($"{row} {string.Join(' ', cells).TrimEnd()}");
        }

        output.WriteLine("Л — лиса, Г — гусь, . — свободная клетка");
    }

    private static char GetSymbol(GameState game, BoardPosition position)
    {
        if (!BoardGeometry.IsPlayable(position))
        {
            return ' ';
        }

        if (!game.Pieces.TryGetValue(position, out Piece piece))
        {
            return '.';
        }

        return piece == Piece.Fox ? 'Л' : 'Г';
    }
}
