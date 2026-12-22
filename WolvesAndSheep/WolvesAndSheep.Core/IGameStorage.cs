namespace WolvesAndSheep.Core;

public interface IGameStorage
{
    void Save(Game game, string path);

    Game Load(string path);
}