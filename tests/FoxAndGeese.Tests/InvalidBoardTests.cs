using FoxAndGeese.Data;

namespace FoxAndGeese.Tests;

public sealed class InvalidBoardTests
{
    [Theory]
    [InlineData("D4", "geese")]
    [InlineData("A1", "geese")]
    [InlineData("C3", "fox")]
    public void LoadRejectsDuplicateSquaresOffBoardPiecesAndExtraFox(string square, string side)
    {
        var snapshot = new GameSnapshot
        {
            Version = GameSnapshot.CurrentVersion,
            GameId = Guid.NewGuid(),
            FoxPlayerName = "Лена",
            GeesePlayerName = "Иван",
            SideToMove = "geese",
            CapturedGeese = 0,
            Pieces =
            [
                new SavedPiece { Square = "D4", Side = "fox" },
                new SavedPiece { Square = square, Side = side }
            ]
        };

        var folder = Directory.CreateTempSubdirectory();
        try
        {
            string path = Path.Combine(folder.FullName, "save.json");
            GameSnapshotFile.Save(path, snapshot);

            Assert.False(GameSnapshotFile.TryLoad(path, out var game, out var error));
            Assert.Null(game);
            Assert.False(string.IsNullOrWhiteSpace(error));
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }
}
