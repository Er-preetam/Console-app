using TaskTracker.Models;

namespace TaskTracker.Interfaces;

/// <summary>
/// Strategy pattern: each sort order is its own class, so new orders
/// can be added without changing the sorting code.
/// </summary>
public interface ISortStrategy
{
    string Name { get; }

    /// <summary>Returns &lt; 0 if a comes before b, 0 if equal, &gt; 0 if a comes after b.</summary>
    int Compare(TaskItem a, TaskItem b);
}
