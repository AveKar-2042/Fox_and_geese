using FoxAndGeese.Console;

namespace FoxAndGeese.Tests;

public sealed class ProgramTests
{
    [Fact]
    public void RunPrintsGameTitle()
    {
        using var output = new StringWriter();

        Program.Run(output);

        Assert.StartsWith($"Лиса и гуси{output.NewLine}", output.ToString());
    }

    [Fact]
    public void RunShowsInitialBoardWithCoordinates()
    {
        using var output = new StringWriter();

        Program.Run(output);

        string[] expected =
        [
            "  A B C D E F G",
            "1     Г Г Г",
            "2     Г Г Г",
            "3 Г Г Г Г Г Г Г",
            "4 . . . Л . . .",
            "5 . . . . . . .",
            "6     . . .",
            "7     . . ."
        ];
        Assert.Equal(expected, output.ToString().Split(output.NewLine).Skip(1).Take(8));
    }
}
