namespace WolvesAndSheep.Core;

public class Position
{
    public int Row { get; }
    public int Column { get; }

    public Position(int row, int column)
    {
        Row = row;
        Column = column;
    }

    public bool IsValid()
    {
        return Row >= 0 && Row < 8 &&
               Column >= 0 && Column < 8;
    }

    public bool IsDarkCell()
    {
        return (Row + Column) % 2 != 0;
    }
}