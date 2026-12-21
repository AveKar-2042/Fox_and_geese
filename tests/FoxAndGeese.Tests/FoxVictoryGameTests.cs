using FoxAndGeese.Console;
using FoxAndGeese.Core;

namespace FoxAndGeese.Tests;

public sealed class FoxVictoryGameTests
{
    [Fact]
    public void FoxWinsFromStartingPositionOnEighthCapture()
    {
        string[] moves =
        [
            "E3 E4", "D4 F4",
            "E2 E3", "F4 E4",
            "C3 C4", "E4 E2",
            "C2 C3", "E2 C2",
            "G3 G4", "C2 D2",
            "B3 B4", "D2 D4",
            "C4 C5", "D4 D5",
            "C1 C2", "D5 B5",
            "E1 E2", "B5 B3",
            "E2 E3", "B3 D3",
            "D1 D2", "D3 D1"
        ];

        var game = GameState.CreateInitial();
        foreach (string text in moves)
        {
            Assert.Null(GameResult.GetWinner(game));
            Assert.True(MoveParser.TryParse(text, out var move), text);
            Assert.Equal(MoveError.None, game.TryStep(move, out var next));
            game = next;
        }

        Assert.Equal(8, game.CapturedGeese);
        Assert.Equal(Side.Fox, GameResult.GetWinner(game));
    }
}
