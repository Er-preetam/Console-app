namespace TaskTracker.Models;

/// <summary>How important a task is. Higher number = more important.</summary>
public enum Priority
{
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4
}

/// <summary>Where a task is in its life cycle (to-do, in progress, done).</summary>
public enum WorkStatus
{
    ToDo,
    InProgress,
    Done
}

/// <summary>The kinds of task the factory can create.</summary>
public enum TaskKind
{
    Standard,
    Bug,
    Feature
}
