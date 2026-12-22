using TaskTracker.Interfaces;
using TaskTracker.Models;

namespace TaskTracker.Strategies;

/// <summary>Most important first. Ties are broken by the earliest due date.</summary>
public class PrioritySortStrategy : ISortStrategy
{
    public string Name => "Priority (highest first)";

    public int Compare(TaskItem a, TaskItem b)
    {
        int result = b.Priority.CompareTo(a.Priority); // b before a = descending
        if (result == 0) result = a.DueDate.CompareTo(b.DueDate);
        return result != 0 ? result : a.Id.CompareTo(b.Id); // ID makes the order unique
    }
}
