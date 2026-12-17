using FoxAndGeese.Console;

namespace FoxAndGeese.Tests;

public sealed class ProgramTests
{
    [Fact]
    public void RunPrintsGameTitle()
    {
        using var output = new StringWriter();

        Program.Run(output);

        Assert.StartsWith($"Лиса и гуси{output.NewLine}", output.ToString());
    }

    [Fact]
    public void RunShowsInitialBoardWithCoordinates()
    {
        using var output = new StringWriter();

        Program.Run(output);

        string[] expected =
        [
            "  A B C D E F G",
            "1     Г Г Г",
            "2     Г Г Г",
            "3 Г Г Г Г Г Г Г",
            "4 . . . Л . . .",
            "5 . . . . . . .",
            "6     . . .",
            "7     . . ."
        ];
        Assert.Equal(expected, output.ToString().Split(output.NewLine).Skip(1).Take(8));
    }

    [Fact]
    public void RunRetriesInvalidInputUntilMoveIsParsed()
    {
        using var input = new StringReader("C3\nQ9 D4\n\n c3   C4 ");
        using var output = new StringWriter();

        Program.Run(output, input);

        string[] lines = output.ToString().Split(output.NewLine);
        Assert.Equal(3, lines.Count(line => line.StartsWith("Неверный формат")));
        Assert.Equal(4, lines.Count(line => line.StartsWith("Введите ход")));
        Assert.Contains("Введён ход C3 C4", lines);
    }

    [Fact]
    public void RunStopsWhenInputEndsAfterAnError()
    {
        using var input = new StringReader("C3");
        using var output = new StringWriter();

        Program.Run(output, input);

        Assert.Contains("Неверный формат", output.ToString());
        Assert.DoesNotContain("Введён ход", output.ToString());
    }
}
