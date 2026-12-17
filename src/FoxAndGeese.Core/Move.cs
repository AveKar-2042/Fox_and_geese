namespace FoxAndGeese.Core;

public readonly record struct BoardPosition(int Row, int Column);

public enum Side
{
    Geese,
    Fox
}

public enum Piece
{
    Goose,
    Fox
}

public readonly record struct Move(BoardPosition From, BoardPosition To);
