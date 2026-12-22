using TaskTracker.Models;

namespace TaskTracker.Factories;

/// <summary>
/// Factory pattern: one place decides which TaskItem subclass to create.
/// The menu code only says "I want a Bug" and does not use 'new BugTask()' itself.
/// </summary>
public static class TaskItemFactory
{
    public static TaskItem Create(TaskKind kind, string title, string assignee, DateTime dueDate, Priority priority)
    {
        TaskItem task = kind switch
        {
            TaskKind.Standard => new StandardTask(),
            TaskKind.Bug => new BugTask(),
            TaskKind.Feature => new FeatureTask(),
            _ => throw new ArgumentException($"Unknown task kind: {kind}")
        };

        task.Title = title;          // validated by the Title property
        task.Assignee = assignee;
        task.DueDate = dueDate.Date;
        task.Priority = priority;
        task.Status = WorkStatus.ToDo;
        task.CreatedOn = DateTime.Now;
        return task;
    }
}
