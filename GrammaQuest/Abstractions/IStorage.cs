namespace GrammaQuest.Abstractions;

public interface IStorage
{
    void Save(string data);
    string Load();
}