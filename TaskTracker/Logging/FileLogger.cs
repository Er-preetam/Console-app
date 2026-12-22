using TaskTracker.Interfaces;

namespace TaskTracker.Logging;

/// <summary>
/// Singleton pattern: there is only ever one FileLogger, so every part of the
/// app writes to the same log file without passing file paths around.
/// </summary>
public sealed class FileLogger : ILogger
{
    // Lazy<T> creates the single instance the first time it is used (thread safe).
    private static readonly Lazy<FileLogger> _instance = new(() => new FileLogger());
    private readonly object _lock = new();

    public static FileLogger Instance => _instance.Value;

    /// <summary>Path of the log file. Set once at start-up.</summary>
    public string LogFilePath { get; set; } = "log.txt";

    // Private constructor: nobody else can create a FileLogger.
    private FileLogger() { }

    public void Info(string message) => Write("INFO ", message);

    public void Error(string message) => Write("ERROR", message);

    private void Write(string level, string message)
    {
        string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {level} {message}";
        try
        {
            lock (_lock)
            {
                string? folder = Path.GetDirectoryName(LogFilePath);
                if (!string.IsNullOrEmpty(folder))
                    Directory.CreateDirectory(folder);
                File.AppendAllText(LogFilePath, line + Environment.NewLine);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Logging must never crash the app, so just tell the user.
            Console.WriteLine($"(Could not write to log file: {ex.Message})");
        }
    }
}
