namespace FoxAndGeese.Core;

public static class BoardGeometry
{
    public const int Size = 7;

    private const int CenterStart = 3;
    private const int CenterEnd = 5;

    public static bool IsPlayable(BoardPosition position)
    {
        if (position.Row < 1 || position.Row > Size ||
            position.Column < 1 || position.Column > Size)
        {
            return false;
        }

        return IsCenter(position.Row) || IsCenter(position.Column);
    }

    private static bool IsCenter(int index)
    {
        return index >= CenterStart && index <= CenterEnd;
    }
}
