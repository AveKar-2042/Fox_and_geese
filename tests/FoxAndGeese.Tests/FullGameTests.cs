using FoxAndGeese.Console;

namespace FoxAndGeese.Tests;

public sealed class FullGameTests : IDisposable
{
    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory();
    private string SavePath => Path.Combine(folder.FullName, "save.json");

    public void Dispose() => folder.Delete(true);

    private static readonly string[] Moves =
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

    [Fact]
    public void GeeseTrapFoxOnD2FromInitialBoard()
    {
        using var input = new StringReader(string.Join(Environment.NewLine, "Иван", "Лена",
            string.Join(Environment.NewLine, Moves), "D2 D1"));
        using var output = new StringWriter();

        Program.Run(output, input, SavePath);

        string[] lines = output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(Moves.Select(move => $"Введён ход {move}"),
            lines.Where(line => line.StartsWith("Введён ход ")));
        Assert.Equal("Победитель — Иван (гуси).", lines.Last());
        Assert.Equal("D2 D1", input.ReadLine());
    }

    [Fact]
    public void MenuStartsAnotherGameAfterVictory()
    {
        string firstGame = string.Join(Environment.NewLine, Moves);
        using var input = new StringReader($"1\nИван\nЛена\n{firstGame}\n1\nАнна\nОлег\nC3 C4");
        using var output = new StringWriter();

        Program.RunMenu(output, input, SavePath);

        string[] lines = output.ToString().Split(output.NewLine);
        int victory = Array.IndexOf(lines, "Победитель — Иван (гуси).");
        Assert.True(victory >= 0);
        string[] afterVictory = lines.Skip(victory + 1).ToArray();
        Assert.Contains("1. Новая игра", afterVictory);
        Assert.Contains("Ходит Анна", afterVictory);
        Assert.Contains("Введён ход C3 C4", afterVictory);
        Assert.Contains("Ходит Олег", afterVictory);
    }

    [Fact]
    public void ReplayingSavedGameCountsVictoryOnce()
    {
        string moves = string.Join("\n", Moves);
        using var input = new StringReader($"1\nИван\nЛена\nsave\n{moves}\n2\n{moves}\n3\n4");
        using var output = new StringWriter();

        Program.RunMenu(output, input, SavePath);

        var lines = output.ToString().Split(output.NewLine);
        Assert.Equal(2, lines.Count(line => line == "Победитель — Иван (гуси)."));
        Assert.Contains("1. Иван — 1", lines);
    }

    [Fact]
    public void BrokenResultsArePreservedAfterVictory()
    {
        string path = Path.Combine(folder.FullName, "results.json");
        File.WriteAllText(path, "{");
        using var input = new StringReader("1\nИван\nЛена\n" + string.Join("\n", Moves) + "\n4");
        using var output = new StringWriter();

        Program.RunMenu(output, input, SavePath);

        Assert.Contains("Не удалось записать результат партии.", output.ToString());
        Assert.Equal("{", File.ReadAllText(path));
    }

    [Theory]
    [InlineData("")]
    [InlineData("1\nИван")]
    [InlineData("1\nИван\nЛена\nC3 C4")]
    public void EndOfInputStopsWithoutReopeningMenu(string text)
    {
        using var input = new StringReader(text);
        using var output = new StringWriter();

        Program.RunMenu(output, input, SavePath);

        Assert.Single(output.ToString().Split(output.NewLine), line => line == "1. Новая игра");
        Assert.DoesNotContain("Победитель", output.ToString());
    }
}
