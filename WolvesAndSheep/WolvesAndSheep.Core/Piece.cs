namespace WolvesAndSheep.Core;

public abstract class Piece
{
    public Position Position { get; private set; }

    protected Piece(Position position)
    {
        Position = position;
    }

   internal void Move(Position newPosition)
    {
        Position = newPosition;
    }

    public abstract bool CanMove(Position target);
}