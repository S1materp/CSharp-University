namespace WolvesAndSheep.Core;

public class Sheep : Piece
{
    public Sheep(Position position) : base(position)
    {
    }

    public override bool CanMove(Position target)
    {
        int rowDifference = target.Row - Position.Row;
        int columnDifference = target.Column - Position.Column;

        return target.IsValid() &&
               target.IsDarkCell() &&
               Math.Abs(rowDifference) == 1 &&
               Math.Abs(columnDifference) == 1;
    }
}