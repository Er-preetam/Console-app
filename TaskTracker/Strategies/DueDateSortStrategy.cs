using TaskTracker.Interfaces;
using TaskTracker.Models;

namespace TaskTracker.Strategies;

/// <summary>Earliest deadline first. Ties are broken by the highest priority.</summary>
public class DueDateSortStrategy : ISortStrategy
{
    public string Name => "Deadline (earliest first)";

    public int Compare(TaskItem a, TaskItem b)
    {
        int result = a.DueDate.CompareTo(b.DueDate);
        if (result == 0) result = b.Priority.CompareTo(a.Priority);
        return result != 0 ? result : a.Id.CompareTo(b.Id); // ID makes the order unique
    }
}
