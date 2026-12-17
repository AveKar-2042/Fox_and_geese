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
        using var input = new StringReader("Иван\nЛена\nC3\nQ9 D4\n\n c3   C4 ");
        using var output = new StringWriter();

        Program.Run(output, input);

        string[] lines = output.ToString().Split(output.NewLine);
        Assert.Equal(3, lines.Count(line => line.StartsWith("Неверный формат")));
        Assert.Equal(5, lines.Count(line => line.StartsWith("Введите ход")));
        Assert.Contains("Введён ход C3 C4", lines);
    }

    [Fact]
    public void RunStopsWhenInputEndsAfterAnError()
    {
        using var input = new StringReader("Иван\nЛена\nC3");
        using var output = new StringWriter();

        Program.Run(output, input);

        Assert.Contains("Неверный формат", output.ToString());
        Assert.DoesNotContain("Введён ход", output.ToString());
    }

    [Fact]
    public void RunRetriesBlankNamesAndShowsBothSides()
    {
        using var input = new StringReader("  \n Иван \n\nЛена\nC3 C4");
        using var output = new StringWriter();

        Program.Run(output, input);

        string text = output.ToString();
        Assert.Equal(2, text.Split(output.NewLine).Count(line => line == "Имя не может быть пустым."));
        Assert.Contains("Гуси — Иван. Лиса — Лена.", text);
        Assert.Contains("Введён ход C3 C4", text);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Иван")]
    public void RunStopsIfInputEndsDuringNameEntry(string names)
    {
        using var input = new StringReader(names);
        using var output = new StringWriter();

        Program.Run(output, input);

        Assert.DoesNotContain("Введите ход", output.ToString());
    }

    [Fact]
    public void RunRedrawsBoardAndSwitchesPlayersAfterEachStep()
    {
        using var input = new StringReader("Иван\nЛена\nC3 C4\nD4 E4");
        using var output = new StringWriter();

        Program.Run(output, input);

        string[] lines = output.ToString().Split(output.NewLine);
        Assert.Equal(new[] { "Ходит Иван", "Ходит Лена", "Ходит Иван" },
            lines.Where(line => line.StartsWith("Ходит ")));
        Assert.Contains("3 Г Г . Г Г Г Г", lines);
        Assert.Contains("4 . . Г Л . . .", lines);
        Assert.Contains("4 . . Г . Л . .", lines);
    }

    [Fact]
    public void RejectedStepKeepsTheSamePlayerAndPosition()
    {
        using var input = new StringReader("Иван\nЛена\nC3 C5\nC3 C4");
        using var output = new StringWriter();

        Program.Run(output, input);

        string[] lines = output.ToString().Split(output.NewLine);
        Assert.Equal(new[] { "Ходит Иван", "Ходит Иван", "Ходит Лена" },
            lines.Where(line => line.StartsWith("Ходит ")));
        Assert.DoesNotContain("Введён ход C3 C5", lines);
        Assert.Contains("4 . . Г Л . . .", lines);
    }

    [Theory]
    [InlineData("A1 C4", "Начальная клетка вне")]
    [InlineData("C4 C5", "нет фигуры")]
    [InlineData("D4 E4", "фигуру соперника")]
    [InlineData("A3 A2", "Конечная клетка вне")]
    [InlineData("D3 D4", "уже занята")]
    [InlineData("C3 C5", "Гусь ходит")]
    public void RejectedMoveExplainsErrorAndLetsSamePlayerRetry(string move, string reason)
    {
        using var input = new StringReader($"Иван\nЛена\n{move}\nC3 C4");
        using var output = new StringWriter();

        Program.Run(output, input);

        string text = output.ToString();
        Assert.Contains(reason, text);
        Assert.Contains("Введён ход C3 C4", text);
        Assert.Equal(2, text.Split(output.NewLine).Count(line => line == "Ходит Иван"));
    }

    [Fact]
    public void DiagonalFoxStepExplainsAllowedDirections()
    {
        using var input = new StringReader("Иван\nЛена\nC3 C4\nD4 E5\nD4 E4");
        using var output = new StringWriter();

        Program.Run(output, input);

        Assert.Contains("по горизонтали или вертикали", output.ToString());
        Assert.Contains("Введён ход D4 E4", output.ToString());
    }
}
