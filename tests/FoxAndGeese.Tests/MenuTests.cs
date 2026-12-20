using FoxAndGeese.Console;

namespace FoxAndGeese.Tests;

public sealed class MenuTests
{
    [Fact]
    public void NewGameStartsAfterInvalidChoice()
    {
        using var input = new StringReader("9\n1\nИван\nЛена\nC3 C4");
        using var output = new StringWriter();

        Program.RunMenu(output, input);

        Assert.Contains("Такого пункта нет", output.ToString());
        Assert.Contains("Введён ход C3 C4", output.ToString());
    }

    [Fact]
    public void ExitStopsReadingWithoutStartingGame()
    {
        using var input = new StringReader("4\n1");
        using var output = new StringWriter();

        Program.RunMenu(output, input);

        Assert.DoesNotContain("Введите имя", output.ToString());
        Assert.Equal("1", input.ReadLine());
    }

    [Fact]
    public void MissingSaveReturnsToMenu()
    {
        using var input = new StringReader("2\n3\n4");
        using var output = new StringWriter();

        Program.RunMenu(output, input, Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()));

        Assert.Contains("Сохранение не найдено", output.ToString());
        string[] lines = output.ToString().Split(output.NewLine);
        Assert.Equal(3, lines.Count(line => line == "1. Новая игра"));
        Assert.Contains("2. Загрузить игру", lines);
        Assert.Contains("3. Рекорды", lines);
        Assert.Contains("4. Выход", lines);
    }
}
