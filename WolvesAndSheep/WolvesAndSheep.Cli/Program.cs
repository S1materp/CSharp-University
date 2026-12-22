using WolvesAndSheep.Core;

IGameStorage storage = new JsonGameStorage();

try
{
    if (args.Length == 0 || args[0] == "--help")
    {
        PrintHelp();
        return 0;
    }

    switch (args[0])
    {
        case "new" when args.Length == 3:
            {
                int column = int.Parse(args[2]);

                Game game = new Game(new Position(7, column));

                storage.Save(game, args[1]);

                PrintGame(game);
                break;
            }

        case "show" when args.Length == 2:
            {
                Game game = storage.Load(args[1]);

                PrintGame(game);
                break;
            }

        case "move" when args.Length == 6:
            {
                Game game = storage.Load(args[1]);

                Position from = new Position(
                    int.Parse(args[2]),
                    int.Parse(args[3])
                );

                Position to = new Position(
                    int.Parse(args[4]),
                    int.Parse(args[5])
                );

                if (!game.TryMove(from, to))
                {
                    Console.WriteLine("Недопустимый ход");
                    return 1;
                }

                storage.Save(game, args[1]);

                PrintGame(game);
                break;
            }

        case "replay" when args.Length == 3:
            {
                Game game = storage.Load(args[1]);

                ReplayManager replay = new ReplayManager(game);

                int step = int.Parse(args[2]);

                if (step < 0 || step > replay.TotalSteps)
                {
                    Console.WriteLine("Недопустимый номер хода");
                    return 1;
                }

                replay.GoToStep(step);

                PrintGame(replay.CurrentGame);
                break;
            }

        default:
            PrintHelp();
            return 1;
    }

    return 0;
}
catch (Exception ex)
{
    Console.WriteLine("Ошибка: " + ex.Message);
    return 1;
}

static void PrintGame(Game game)
{
    Console.WriteLine("  0 1 2 3 4 5 6 7");

    for (int row = 0; row < 8; row++)
    {
        Console.Write(row + " ");

        for (int column = 0; column < 8; column++)
        {
            Position position = new Position(row, column);
            Piece? piece = game.Board.GetPieceAt(position);

            char symbol = '.';

            if (piece is Wolf)
                symbol = 'W';
            else if (piece is Sheep)
                symbol = 'S';

            Console.Write(symbol + " ");
        }

        Console.WriteLine();
    }

    if (game.Winner == PlayerSide.Sheep)
        Console.WriteLine("Овца победила");
    else if (game.Winner == PlayerSide.Wolves)
        Console.WriteLine("Волки победили");
    else if (game.CurrentPlayer == PlayerSide.Sheep)
        Console.WriteLine("Ход овцы");
    else
        Console.WriteLine("Ход волков");

    Console.WriteLine("Ходов: " + game.History.Count);
}

static void PrintHelp()
{
    Console.WriteLine("Волки и овцы");
    Console.WriteLine("new <файл> <столбец>");
    Console.WriteLine("show <файл>");
    Console.WriteLine("move <файл> <строка> <столбец> <новая строка> <новый столбец>");
    Console.WriteLine("replay <файл> <номер хода>");
    Console.WriteLine("Координаты от 0 до 7.");
}