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

        output.WriteLine("Введите ход (например, C3 C4):");
        if (MoveParser.TryParse(input.ReadLine(), out Move move))
        {
            output.WriteLine($"Введён ход {FormatSquare(move.From)} {FormatSquare(move.To)}");
        }
    }

    private static string FormatSquare(BoardPosition square)
    {
        return $"{(char)('A' + square.Column - 1)}{square.Row}";
    }
}
