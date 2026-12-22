namespace WolvesAndSheep.Core;

public class ReplayManager
{
    private readonly Position startPosition;
    private readonly List<Move> moves;

    public int CurrentStep { get; private set; }

    public int TotalSteps => moves.Count;

    public Game CurrentGame { get; private set; }

    public ReplayManager(Game game)
    {
        startPosition = game.StartPosition;
        moves = game.History.ToList();

        CurrentGame = new Game(startPosition);
        CurrentStep = 0;
    }

    public void Next()
    {
        if (CurrentStep < TotalSteps)
            GoToStep(CurrentStep + 1);
    }

    public void Previous()
    {
        if (CurrentStep > 0)
            GoToStep(CurrentStep - 1);
    }

    public void GoToStep(int step)
    {
        if (step < 0 || step > TotalSteps)
            return;

        Game game = new Game(startPosition);

        for (int i = 0; i < step; i++)
        {
            Move move = moves[i];

            if (!game.TryMove(move.From, move.To))
            {
                throw new InvalidOperationException(
                    "Ошибка воспроизведения хода"
                );
            }
        }

        CurrentGame = game;
        CurrentStep = step;
    }
}