using GrammaQuest.Abstractions;

namespace GrammaQuest.Infrastructure;

public class InMemoryStorage : IStorage
{
    private string _storedData = string.Empty;

    public void Save(string data)
    {
        _storedData = data ?? string.Empty;
    }

    public string Load()
    {
        return _storedData;
    }
}