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
        BoardRenderer.Draw(output, GameState.CreateInitial());
        if (input is null)
        {
            return;
        }

        while (true)
        {
            output.WriteLine("Введите ход (например, C3 C4):");
            string? line = input.ReadLine();
            if (line is null)
            {
                return;
            }

            if (MoveParser.TryParse(line, out Move move))
            {
                output.WriteLine($"Введён ход {FormatSquare(move.From)} {FormatSquare(move.To)}");
                return;
            }

            output.WriteLine("Неверный формат. Введите две клетки через пробел, используя буквы A–G и цифры 1–7.");
        }
    }

    private static string FormatSquare(BoardPosition square)
    {
        return $"{(char)('A' + square.Column - 1)}{square.Row}";
    }
}
