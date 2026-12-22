namespace WolvesAndSheep.Core;

public class Move
{
    public Position From { get; }
    public Position To { get; }
    public PlayerSide Player { get; }

    public Move(Position from, Position to, PlayerSide player)
    {
        From = from;
        To = to;
        Player = player;
    }

    public override string ToString()
    {
        string name = Player == PlayerSide.Sheep
            ? "Овца"
            : "Волки";

        return $"{name}: ({From.Row}, {From.Column}) → ({To.Row}, {To.Column})";
    }
}