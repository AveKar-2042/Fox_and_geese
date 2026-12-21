using FoxAndGeese.Core;
using FoxAndGeese.Data;

namespace FoxAndGeese.Tests;

public sealed class CaptureSaveTests
{
    [Fact]
    public void SavedCaptureKeepsBoardTurnAndAvailableMoves()
    {
        var start = GameState.CreateInitial();
        Assert.Equal(MoveError.None, start.TryStep(new Move(new(3, 3), new(4, 3)), out var foxTurn));
        Assert.Equal(MoveError.None, foxTurn.TryStep(new Move(new(4, 4), new(4, 2)), out var game));
        var snapshot = GameSnapshotFactory.Create(Guid.NewGuid(), "Лена", "Иван",
            game.SideToMove, game.CapturedGeese, game.Pieces);

        var folder = Directory.CreateTempSubdirectory();
        try
        {
            string path = Path.Combine(folder.FullName, "save.json");
            GameSnapshotFile.Save(path, snapshot);
            var restored = GameSnapshotReader.Restore(GameSnapshotFile.Load(path));

            Assert.Equal(1, restored.CapturedGeese);
            Assert.Equal(Side.Geese, restored.SideToMove);
            Assert.Equal(game.Pieces.Count, restored.Pieces.Count);
            foreach (var (square, piece) in game.Pieces)
            {
                Assert.Equal(piece, restored.Pieces[square]);
            }

            var moves = GooseMoves.GetLegalMoves(game).ToHashSet();
            Assert.True(moves.SetEquals(GooseMoves.GetLegalMoves(restored)));
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }
}
