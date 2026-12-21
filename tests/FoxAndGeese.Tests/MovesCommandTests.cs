using FoxAndGeese.Console;

namespace FoxAndGeese.Tests;

public sealed class MovesCommandTests
{
    [Fact]
    public void MovesShowsOnlyCurrentSidesOptionsAndKeepsTurn()
    {
        using var input = new StringReader("Иван\nЛена\n MOVES \nC3 C4\nmoves\nD4 B4");
        using var output = new StringWriter();

        Program.Run(output, input);

        string[] screens = output.ToString().Split("Доступные ходы:");
        Assert.Equal(3, screens.Length);
        string[] geese = screens[1].Split(output.NewLine);
        string[] fox = screens[2].Split(output.NewLine);
        Assert.Contains("C3 C4", geese);
        Assert.DoesNotContain("D3 D4", geese);
        Assert.Contains("Введён ход C3 C4", geese);
        Assert.Contains("D4 B4", fox);
        Assert.DoesNotContain("D4 C4", fox);
        Assert.DoesNotContain("A3 A4", fox);
        Assert.Contains("Введён ход D4 B4", fox);
    }
}
