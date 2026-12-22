namespace WolvesAndSheep.Core;

public class Wolf : Piece
{
    public Wolf(Position position) : base(position)
    {
    }

    public override bool CanMove(Position target)
    {
        int rowDifference = target.Row - Position.Row;
        int columnDifference = target.Column - Position.Column;

        return target.IsValid() &&
               target.IsDarkCell() &&
               rowDifference == 1 &&
               Math.Abs(columnDifference) == 1;
    }
}