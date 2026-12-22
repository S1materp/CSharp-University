using System.Text.Json;
using System.Text.Json.Serialization;

namespace WolvesAndSheep.Core;

public class JsonGameStorage : IGameStorage
{
    private readonly JsonSerializerOptions options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public void Save(Game game, string path)
    {
        GameData data = new GameData
        {
            StartPosition = game.StartPosition,
            Moves = game.History.ToList()
        };

        string json = JsonSerializer.Serialize(data, options);

        File.WriteAllText(path, json);
    }

    public Game Load(string path)
    {
        string json = File.ReadAllText(path);

        GameData? data = JsonSerializer.Deserialize<GameData>(
            json, options
        );

        if (data == null ||
            data.StartPosition == null ||
            data.Moves == null)
        {
            throw new InvalidDataException(
                "Некорректный файл партии"
            );
        }

        Game game = new Game(data.StartPosition);

        foreach (Move move in data.Moves)
        {
            if (move == null ||
                move.From == null ||
                move.To == null ||
                move.Player != game.CurrentPlayer ||
                !game.TryMove(move.From, move.To))
            {
                throw new InvalidDataException(
                    "В файле содержится недопустимый ход"
                );
            }
        }

        return game;
    }
}