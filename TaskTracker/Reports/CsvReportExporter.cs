using System.Text;
using TaskTracker.Interfaces;
using TaskTracker.Models;

namespace TaskTracker.Reports;

/// <summary>Writes overdue and upcoming tasks to a CSV file that opens in Excel.</summary>
public class CsvReportExporter : IReportExporter
{
    public int Export(IEnumerable<TaskItem> tasks, string filePath, DateTime today, int upcomingDays)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Category,Id,Type,Title,Assignee,Priority,Status,DueDate,DaysUntilDue");

        int count = 0;
        foreach (TaskItem task in tasks.OrderBy(t => t.DueDate))
        {
            string? category = task.IsOverdue(today) ? "Overdue"
                : task.IsUpcoming(today, upcomingDays) ? "Upcoming"
                : null;

            if (category == null)
                continue;

            int daysLeft = (task.DueDate.Date - today.Date).Days;
            sb.AppendLine(string.Join(",",
                category,
                task.Id,
                task.TypeName,
                task.Title,
                Escape(task.Assignee),
                task.Priority,
                task.Status,
                task.DueDate.ToString("yyyy-MM-dd"),
                daysLeft));
            count++;
        }

        string? folder = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(folder))
            Directory.CreateDirectory(folder);

        File.WriteAllText(filePath, sb.ToString());
        return count;
    }

    /// <summary>Wraps a value in quotes if it contains a comma, quote or new line.</summary>
    public static string Escape(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        return value;
    }
}
