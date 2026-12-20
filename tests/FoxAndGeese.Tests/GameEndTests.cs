using FoxAndGeese.Console;
using FoxAndGeese.Core;

namespace FoxAndGeese.Tests;

public sealed class GameEndTests : IDisposable
{
    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory();
    private string SavePath => Path.Combine(folder.FullName, "save.json");

    public void Dispose() => folder.Delete(true);

    [Fact]
    public void LastGooseStepTrapsFoxAndEndsInput()
    {
        var pieces = new Dictionary<BoardPosition, Piece>
        {
            [new(7, 3)] = Piece.Fox,
            [new(7, 4)] = Piece.Goose,
            [new(6, 5)] = Piece.Goose,
            [new(6, 3)] = Piece.Goose,
            [new(5, 3)] = Piece.Goose
        };
        var game = new GameState(pieces, Side.Geese, 0);
        using var input = new StringReader("E6 E7\nC7 E7");
        using var output = new StringWriter();

        Program.Play(game, "Иван", "Лена", input, output, SavePath);

        Assert.Contains("Победитель — Иван (гуси).", output.ToString());
        Assert.Equal("C7 E7", input.ReadLine());
    }

    [Fact]
    public void OnlyAvailableJumpWinsOnEighthCapture()
    {
        var pieces = new Dictionary<BoardPosition, Piece>
        {
            [new(7, 3)] = Piece.Fox,
            [new(7, 4)] = Piece.Goose,
            [new(6, 3)] = Piece.Goose,
            [new(5, 3)] = Piece.Goose,
            [new(3, 1)] = Piece.Goose,
            [new(3, 2)] = Piece.Goose,
            [new(3, 3)] = Piece.Goose
        };
        var game = new GameState(pieces, Side.Fox, 7);
        using var input = new StringReader("C7 E7\nA3 A4");
        using var output = new StringWriter();

        Program.Play(game, "Иван", "Лена", input, output, SavePath);

        Assert.Contains("7     . . Л", output.ToString());
        Assert.Contains("Победитель — Лена (лиса).", output.ToString());
        Assert.Equal("A3 A4", input.ReadLine());
    }

    [Fact]
    public void FoxWinsWhenGeeseCannotMove()
    {
        var pieces = new Dictionary<BoardPosition, Piece> { [new(4, 4)] = Piece.Fox };
        foreach (int column in new[] { 1, 2, 6, 7 })
        {
            pieces.Add(new BoardPosition(5, column), Piece.Goose);
        }
        pieces.Add(new BoardPosition(7, 3), Piece.Goose);
        pieces.Add(new BoardPosition(7, 4), Piece.Goose);

        Assert.Equal(Side.Fox, GameResult.GetWinner(new GameState(pieces, Side.Geese, 7)));
    }
}
