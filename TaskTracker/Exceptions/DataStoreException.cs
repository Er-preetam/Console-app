namespace TaskTracker.Exceptions;

/// <summary>Thrown when the data file cannot be written.</summary>
public class DataStoreException : Exception
{
    public DataStoreException(string message, Exception inner) : base(message, inner) { }
}
