namespace WolvesAndSheep.Core;

public class Board
{
    private readonly List<Piece> pieces = new();

    public IReadOnlyList<Piece> Pieces => pieces.AsReadOnly();

    public Board(Position sheepStart)
    {
        if (!sheepStart.IsValid() ||
            !sheepStart.IsDarkCell() ||
            sheepStart.Row != 7)
        {
            throw new ArgumentException("Недопустимая стартовая позиция овцы");
        }

        for (int column = 1; column < 8; column += 2)
        {
            pieces.Add(new Wolf(new Position(0, column)));
        }

        pieces.Add(new Sheep(sheepStart));
    }

    public Piece? GetPieceAt(Position position)
    {
        foreach (Piece piece in pieces)
        {
            if (piece.Position.Row == position.Row &&
                piece.Position.Column == position.Column)
            {
                return piece;
            }
        }

        return null;
    }

    internal bool TryMove(Position from, Position to)
    {
        Piece? piece = GetPieceAt(from);

        if (piece == null)
            return false;

        if (!piece.CanMove(to))
            return false;

        if (GetPieceAt(to) != null)
            return false;

        piece.Move(to);

        return true;
    }

    public List<Position> GetAvailableMoves(Position from)
    {
        List<Position> moves = new();

        Piece? piece = GetPieceAt(from);

        if (piece == null)
            return moves;

        for (int row = -1; row <= 1; row += 2)
        {
            for (int column = -1; column <= 1; column += 2)
            {
                Position target = new Position(
                    from.Row + row,
                    from.Column + column
                );

                if (piece.CanMove(target) &&
                    GetPieceAt(target) == null)
                {
                    moves.Add(target);
                }
            }
        }

        return moves;
    }
}