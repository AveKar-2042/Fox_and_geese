using FoxAndGeese.Console;
using FoxAndGeese.Core;
using FoxAndGeese.Data;

namespace FoxAndGeese.Tests;

public sealed class RecordsMenuTests
{
    [Fact]
    public void RecordsShowPlayersInOrderOfWins()
    {
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            string path = Path.Combine(folder.FullName, "results.json");
            foreach (string name in new[] { "Иван", "Лена", "Лена" })
            {
                MatchResultFile.Add(path, new MatchResult(Guid.NewGuid(), name, Side.Fox));
            }

            using var output = new StringWriter();
            using var input = new StringReader("3\n4");
            Program.RunMenu(output, input, Path.Combine(folder.FullName, "save.json"));

            Assert.Contains($"1. Лена — 2{output.NewLine}2. Иван — 1", output.ToString());
        }
        finally
        {
            folder.Delete(true);
        }
    }

    [Fact]
    public void EmptyAndBrokenRecordsReturnToMenu()
    {
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            string save = Path.Combine(folder.FullName, "save.json");
            using var output = new StringWriter();
            Program.RunMenu(output, new StringReader("3\n4"), save);
            Assert.Contains("Пока нет завершённых партий.", output.ToString());

            File.WriteAllText(Path.Combine(folder.FullName, "results.json"), "{");
            using var input = new StringReader("3\n4\n1");
            Program.RunMenu(output, input, save);
            Assert.Contains("Файл рекордов повреждён.", output.ToString());
            Assert.Equal("1", input.ReadLine());
        }
        finally
        {
            folder.Delete(true);
        }
    }
}
