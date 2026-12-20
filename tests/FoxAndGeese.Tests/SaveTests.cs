using FoxAndGeese.Console;
using FoxAndGeese.Core;
using FoxAndGeese.Data;

namespace FoxAndGeese.Tests;

public sealed class SaveTests
{
    [Fact]
    public void SaveKeepsThePositionAndLetsTheFoxPlay()
    {
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            string path = Path.Combine(folder.FullName, "data", "save.json");
            using var input = new StringReader("C3 C4\n SAVE \nD4 B4");
            using var output = new StringWriter();

            Program.Play(GameState.CreateInitial(), "Иван", "Лена", input, output, path);

            GameSnapshot saved = GameSnapshotFile.Load(path);
            Assert.Equal("Иван", saved.GeesePlayerName);
            Assert.Equal("Лена", saved.FoxPlayerName);
            Assert.NotEqual(Guid.Empty, saved.GameId);
            GameState restored = GameSnapshotReader.Restore(saved);
            Assert.Equal(Side.Fox, restored.SideToMove);
            Assert.Equal(Piece.Goose, restored.Pieces[new BoardPosition(4, 3)]);
            Assert.Contains("Партия сохранена.", output.ToString());
            Assert.Contains("Введён ход D4 B4", output.ToString());
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    [Fact]
    public void LoadResumesFoxTurnAndKeepsGameIdAfterCapture()
    {
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            string path = Path.Combine(folder.FullName, "save.json");
            using var start = new StringReader("1\nИван\nЛена\nC3 C4\nsave");
            Program.RunMenu(TextWriter.Null, start, path);
            var original = GameSnapshotFile.Load(path);

            using var resume = new StringReader("2\nD4 B4\nsave");
            using var output = new StringWriter();
            Program.RunMenu(output, resume, path);

            var saved = GameSnapshotFile.Load(path);
            Assert.Equal(original.GameId, saved.GameId);
            Assert.Equal(1, saved.CapturedGeese);
            Assert.Contains("Ходит Лена", output.ToString());
            Assert.Contains("Ходит Иван", output.ToString());
            Assert.DoesNotContain("Введите имя", output.ToString());
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }
}
