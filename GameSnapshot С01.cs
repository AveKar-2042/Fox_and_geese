namespace FoxAndGeese.Data;

public sealed record GameSnapshot
{
    public const int CurrentVersion = 1;

    public required int Version { get; init; }
    public required Guid GameId { get; init; }
    public required string FoxPlayerName { get; init; }
    public required string GeesePlayerName { get; init; }
    public required string SideToMove { get; init; }
    public required int CapturedGeese { get; init; }
    public required SavedPiece[] Pieces { get; init; }
}

public sealed record SavedPiece
{
    public required string Square { get; init; }
    public required string Side { get; init; }
}
