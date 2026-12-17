using FoxAndGeese.Core;

namespace FoxAndGeese.Console;

public static class Program
{
    public static void Main()
    {
        Run(System.Console.Out, System.Console.In);
    }

    public static void Run(TextWriter output, TextReader? input = null)
    {
        output.WriteLine("Лиса и гуси");
        var game = GameState.CreateInitial();
        BoardRenderer.Draw(output, game);
        if (input is null)
        {
            return;
        }

        string? geesePlayer = ReadName(input, output, "гусей");
        if (geesePlayer is null)
        {
            return;
        }

        string? foxPlayer = ReadName(input, output, "лису");
        if (foxPlayer is null)
        {
            return;
        }

        output.WriteLine($"Гуси — {geesePlayer}. Лиса — {foxPlayer}.");
        while (true)
        {
            string currentPlayer = game.SideToMove == Side.Geese ? geesePlayer : foxPlayer;
            output.WriteLine($"Ходит {currentPlayer}");
            output.WriteLine("Введите ход (например, C3 C4):");
            string? line = input.ReadLine();
            if (line is null)
            {
                return;
            }

            if (!MoveParser.TryParse(line, out Move move))
            {
                output.WriteLine("Неверный формат. Введите две клетки через пробел, используя буквы A–G и цифры 1–7.");
                continue;
            }

            if (game.TryStep(move, out GameState next) != MoveError.None)
            {
                output.WriteLine("Недопустимый ход. Попробуйте ещё раз.");
                continue;
            }

            game = next;
            output.WriteLine($"Введён ход {FormatSquare(move.From)} {FormatSquare(move.To)}");
            BoardRenderer.Draw(output, game);
        }
    }

    private static string? ReadName(TextReader input, TextWriter output, string side)
    {
        while (true)
        {
            output.WriteLine($"Введите имя игрока за {side}:");
            string? name = input.ReadLine()?.Trim();
            if (name is null || name.Length > 0)
            {
                return name;
            }

            output.WriteLine("Имя не может быть пустым.");
        }
    }

    private static string FormatSquare(BoardPosition square)
    {
        return $"{(char)('A' + square.Column - 1)}{square.Row}";
    }
}
