using FoxAndGeese.Console;
using FoxAndGeese.Core;

namespace FoxAndGeese.Tests;

public sealed class MoveParserTests
{
    [Theory]
    [InlineData("C3 C4")]
    [InlineData(" c3   C4 ")]
    [InlineData("C3\tc4")]
    public void ReadsBothSquares(string input)
    {
        Assert.True(MoveParser.TryParse(input, out Move move));
        Assert.Equal(new BoardPosition(3, 3), move.From);
        Assert.Equal(new BoardPosition(4, 3), move.To);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("C3")]
    [InlineData("Q9 D4")]
    [InlineData("C3 C4 D4")]
    public void RejectsMalformedMoves(string? input)
    {
        Assert.False(MoveParser.TryParse(input, out _));
    }
}
