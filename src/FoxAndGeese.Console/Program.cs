using FoxAndGeese.Core;

namespace FoxAndGeese.Console;

public static class Program
{
    public static void Main()
    {
        Run(System.Console.Out);
    }

    public static void Run(TextWriter output)
    {
        output.WriteLine("Лиса и гуси");
        BoardRenderer.Draw(output, GameState.CreateInitial());
    }
}
