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
}
