using FoxAndGeese.Console;
using FoxAndGeese.Data;

namespace FoxAndGeese.Tests;

public sealed class PauseTests : IDisposable
{
    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory();

    public void Dispose() => folder.Delete(true);

    [Fact]
    public void PauseReturnsToMenuAndLetsFoxResume()
    {
        string path = Path.Combine(folder.FullName, "save.json");
        using var input = new StringReader("1\nИван\nЛена\nC3 C4\n PAUSE \n2\nD4 B4\nsave");
        using var output = new StringWriter();

        Program.RunMenu(output, input, path);

        Assert.Equal(2, output.ToString().Split(output.NewLine).Count(line => line == "1. Новая игра"));
        Assert.Equal(1, GameSnapshotFile.Load(path).CapturedGeese);
        Assert.False(File.Exists(Path.Combine(folder.FullName, "results.json")));
    }

    [Fact]
    public void FailedPauseKeepsCurrentTurn()
    {
        string path = Path.Combine(folder.FullName, "save.json");
        Directory.CreateDirectory(path);
        using var input = new StringReader("1\nИван\nЛена\nC3 C4\npause\nD4 B4");
        using var output = new StringWriter();

        Program.RunMenu(output, input, path);

        Assert.DoesNotContain("Партия сохранена.", output.ToString());
        Assert.Contains("Введён ход D4 B4", output.ToString());
    }
}
