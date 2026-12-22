namespace TaskTracker.Exceptions;

/// <summary>Thrown when a task ID does not exist.</summary>
public class TaskNotFoundException : Exception
{
    public int TaskId { get; }

    public TaskNotFoundException(int taskId)
        : base($"No task found with ID {taskId}.")
    {
        TaskId = taskId;
    }
}
