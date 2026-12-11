using FoxAndGeese.Console;

namespace FoxAndGeese.Tests;

public sealed class ProgramTests
{
    [Fact]
    public void RunPrintsGameTitle()
    {
        using var output = new StringWriter();

        Program.Run(output);

        Assert.Equal($"Лиса и гуси{output.NewLine}", output.ToString());
    }
}
