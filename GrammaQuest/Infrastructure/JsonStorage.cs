using System.Text;
using GrammaQuest.Abstractions;

namespace GrammaQuest.Infrastructure;

public class JsonStorage : IStorage, IDisposable
{
    private readonly string _filePath;
    private FileStream? _activeStream;
    private bool _disposed;

    public JsonStorage()
        : this(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "GrammaQuest",
            "progres.json"))
    {
    }

    public JsonStorage(string filePath)
    {
        _filePath = filePath;
        string? directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }

    public void Save(string data)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        try
        {
            _activeStream = new FileStream(_filePath, FileMode.Create, FileAccess.Write, FileShare.None);
            using var writer = new StreamWriter(_activeStream, Encoding.UTF8, leaveOpen: false);
            writer.Write(data);
            writer.Flush();
        }
        catch (Exception ex)
        {
            throw new ProgressStorageException("Failed to save progress to JSON file.", ex);
        }
        finally
        {
            _activeStream?.Dispose();
            _activeStream = null;
        }
    }

    public string Load()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (!File.Exists(_filePath))
        {
            return string.Empty;
        }

        try
        {
            _activeStream = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            using var reader = new StreamReader(_activeStream, Encoding.UTF8, leaveOpen: false);
            return reader.ReadToEnd();
        }
        catch (Exception ex)
        {
            throw new ProgressStorageException("Failed to load progress from JSON file.", ex);
        }
        finally
        {
            _activeStream?.Dispose();
            _activeStream = null;
        }
    }

    public void Dispose()
    {
        if (_disposed) return;

        _activeStream?.Dispose();
        _activeStream = null;
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}