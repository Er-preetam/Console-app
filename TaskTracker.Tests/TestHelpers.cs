using TaskTracker.Interfaces;
using TaskTracker.Models;

namespace TaskTracker.Tests;

/// <summary>A logger that remembers messages in memory instead of writing a file.</summary>
public class FakeLogger : ILogger
{
    public List<string> Messages { get; } = new();
    public void Info(string message) => Messages.Add("INFO " + message);
    public void Error(string message) => Messages.Add("ERROR " + message);
}

public static class TestData
{
    public static TaskItem Task(int id, Priority priority, string due, WorkStatus status = WorkStatus.ToDo) =>
        new StandardTask
        {
            Id = id,
            Title = $"Task {id}",
            Priority = priority,
            DueDate = DateTime.Parse(due),
            Status = status
        };

    /// <summary>Creates a unique temporary file path for one test.</summary>
    public static string TempFile(string name) =>
        Path.Combine(Path.GetTempPath(), "TaskTrackerTests_" + Guid.NewGuid().ToString("N"), name);
}
