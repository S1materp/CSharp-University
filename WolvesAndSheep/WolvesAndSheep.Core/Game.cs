namespace WolvesAndSheep.Core;

public class Game
{
    private readonly List<Move> history = new();

    public Board Board { get; }
    public Position StartPosition { get; }

    public PlayerSide CurrentPlayer { get; private set; }
        = PlayerSide.Sheep;

    public PlayerSide? Winner { get; private set; }

    public IReadOnlyList<Move> History => history.AsReadOnly();

    public event EventHandler? GameChanged;

    public Game(Position sheepStart)
    {
        StartPosition = sheepStart;
        Board = new Board(sheepStart);
    }

    public bool TryMove(Position from, Position to)
    {
        if (Winner != null)
            return false;

        Piece? piece = Board.GetPieceAt(from);

        if (piece == null || !IsCurrentPlayersPiece(piece))
            return false;

        if (!Board.TryMove(from, to))
            return false;

        history.Add(new Move(from, to, CurrentPlayer));

        CheckWinner();

        if (Winner == null)
        {
            CurrentPlayer = CurrentPlayer == PlayerSide.Sheep
                ? PlayerSide.Wolves
                : PlayerSide.Sheep;

            if (CurrentPlayer == PlayerSide.Wolves && !WolvesCanMove())
            {
                CurrentPlayer = PlayerSide.Sheep;
            }
        }

        GameChanged?.Invoke(this, EventArgs.Empty);

        return true;
    }

    public List<Position> GetAvailableMoves(Position from)
    {
        Piece? piece = Board.GetPieceAt(from);

        if (Winner != null ||
            piece == null ||
            !IsCurrentPlayersPiece(piece))
        {
            return new List<Position>();
        }

        return Board.GetAvailableMoves(from);
    }

    private bool IsCurrentPlayersPiece(Piece piece)
    {
        if (CurrentPlayer == PlayerSide.Sheep)
            return piece is Sheep;

        return piece is Wolf;
    }

    private void CheckWinner()
    {
        Sheep sheep = Board.Pieces.OfType<Sheep>().Single();

        if (sheep.Position.Row == 0)
        {
            Winner = PlayerSide.Sheep;
        }
        else if (Board.GetAvailableMoves(sheep.Position).Count == 0)
        {
            Winner = PlayerSide.Wolves;
        }
    }

    private bool WolvesCanMove()
    {
        foreach (Piece piece in Board.Pieces)
        {
            if (piece is Wolf &&
                Board.GetAvailableMoves(piece.Position).Count > 0)
            {
                return true;
            }
        }

        return false;
    }
}