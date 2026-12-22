using TaskTracker.Exceptions;
using TaskTracker.Models;
using TaskTracker.Reports;
using TaskTracker.Repositories;
using TaskTracker.Services;

namespace TaskTracker.Tests;

public class TaskServiceTests
{
    private readonly FakeLogger _logger = new();
    private readonly string _folder = Path.GetDirectoryName(TestData.TempFile("x"))!;
    private readonly TaskService _service;

    public TaskServiceTests()
    {
        var repo = new JsonTaskRepository(Path.Combine(_folder, "tasks.json"), _logger);
        repo.Load();
        _service = new TaskService(repo, _logger, new CsvReportExporter());

        _service.AddTask(new StandardTask { Title = "Write docs", Assignee = "Maria", DueDate = new DateTime(2026, 12, 10) });
        _service.AddTask(new BugTask { Title = "Fix login", Assignee = "Sara", DueDate = new DateTime(2026, 12, 15) });
        _service.AddTask(new StandardTask { Title = "Plan sprint", Assignee = "Ali", DueDate = new DateTime(2027, 2, 1) });
    }

    [Fact]
    public void UpdateStatus_ChangesStatusAndWritesLog()
    {
        _service.UpdateStatus(2, WorkStatus.InProgress);

        Assert.Equal(WorkStatus.InProgress, _service.FindById(2).Status);
        Assert.Contains(_logger.Messages, m => m.Contains("Status updated: #2"));
    }

    [Fact]
    public void UpdateStatus_UnknownId_ThrowsTaskNotFoundException()
    {
        Assert.Throws<TaskNotFoundException>(() => _service.UpdateStatus(99, WorkStatus.Done));
    }

    [Fact]
    public void Search_IsCaseInsensitiveAndMatchesAssignee()
    {
        Assert.Single(_service.Search("LOGIN"));
        Assert.Single(_service.Search("maria"));
    }

    [Fact]
    public void ExportReport_WritesOnlyOverdueAndUpcomingTasks()
    {
        string path = Path.Combine(_folder, "report.csv");

        int count = _service.ExportReport(path, new DateTime(2026, 12, 12), 7);

        string[] lines = File.ReadAllLines(path);
        Assert.Equal(2, count);
        Assert.Equal(3, lines.Length); // header + 2 rows
        Assert.StartsWith("Overdue,1,", lines[1]);
        Assert.StartsWith("Upcoming,2,", lines[2]);
    }

    [Fact]
    public void CsvEscape_QuotesValuesWithCommas()
    {
        Assert.Equal("\"Fix login, logout\"", CsvReportExporter.Escape("Fix login, logout"));
    }
}
