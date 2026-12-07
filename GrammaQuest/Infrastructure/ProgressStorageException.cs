namespace GrammaQuest.Infrastructure;

public sealed class ProgressStorageException : Exception
{
    public ProgressStorageException(string message)
        : base(message)
    {
    }

    public ProgressStorageException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}