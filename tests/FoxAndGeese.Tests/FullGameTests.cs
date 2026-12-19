using FoxAndGeese.Console;

namespace FoxAndGeese.Tests;

public sealed class FullGameTests
{
    [Fact]
    public void GeeseTrapFoxOnD2FromInitialBoard()
    {
        string[] moves =
        [
            "C3 C4", "D4 B4",
            "G3 G4", "B4 A4",
            "F3 F4", "A4 B4",
            "A3 A4", "B4 B5",
            "C2 C3", "B5 B4",
            "D3 D4", "B4 B5",
            "G4 G5", "B5 C5",
            "D2 D3", "C5 C4",
            "F4 F5", "C4 C2",
            "B3 B4", "C2 D2",
            "C1 C2"
        ];
        using var input = new StringReader(string.Join(Environment.NewLine, "Иван", "Лена",
            string.Join(Environment.NewLine, moves), "D2 D1"));
        using var output = new StringWriter();

        Program.Run(output, input);

        string[] lines = output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(moves.Select(move => $"Введён ход {move}"),
            lines.Where(line => line.StartsWith("Введён ход ")));
        Assert.Equal("Победитель — Иван (гуси).", lines.Last());
        Assert.Equal("D2 D1", input.ReadLine());
    }
}
