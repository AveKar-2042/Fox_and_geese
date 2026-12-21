using FoxAndGeese.Core;
using FoxAndGeese.Data;

namespace FoxAndGeese.Tests;

public sealed class MatchResultFileTests
{
    [Fact]
    public void DifferentGamesBySameWinnerAreBothSaved()
    {
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            string path = Path.Combine(folder.FullName, "data", "results.json");
            var first = new MatchResult(Guid.NewGuid(), "Лена", Side.Fox);
            var second = new MatchResult(Guid.NewGuid(), "Лена", Side.Geese);

            Assert.Empty(MatchResultFile.Load(path));
            MatchResultFile.Add(path, first);
            MatchResultFile.Add(path, second);

            var saved = MatchResultFile.Load(path);
            Assert.Equal(2, saved.Count);
            Assert.Equal(first, saved[0]);
            Assert.Equal(second, saved[1]);
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }
}
