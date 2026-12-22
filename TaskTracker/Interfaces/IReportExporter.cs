using TaskTracker.Models;

namespace TaskTracker.Interfaces;

/// <summary>Exports a report of overdue and upcoming tasks to a file.</summary>
public interface IReportExporter
{
    /// <returns>The number of tasks written to the report.</returns>
    int Export(IEnumerable<TaskItem> tasks, string filePath, DateTime today, int upcomingDays);
}
