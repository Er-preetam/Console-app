namespace TaskTracker.Interfaces;

/// <summary>Writes messages about important actions (task created, status changed, errors).</summary>
public interface ILogger
{
    void Info(string message);
    void Error(string message);
}
