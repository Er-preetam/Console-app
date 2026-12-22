using System.Diagnostics;
using TaskTracker.Algorithms;
using TaskTracker.Exceptions;
using TaskTracker.Interfaces;
using TaskTracker.Models;

namespace TaskTracker.Services;

/// <summary>Result of timing the manual sort against the built-in sort.</summary>
public record SortComparison(string StrategyName, int TaskCount, double ManualMs, double BuiltInMs, bool SameOrder);

/// <summary>
/// The "business logic" of the app. The menu calls this class; this class
/// talks to the repository, logger and report exporter through interfaces.
/// </summary>
public class TaskService
{
    private readonly IRepository<TaskItem> _repository;
    private readonly ILogger _logger;
    private readonly IReportExporter _exporter;

    public TaskService(IRepository<TaskItem> repository, ILogger logger, IReportExporter exporter)
    {
        _repository = repository;
        _logger = logger;
        _exporter = exporter;
    }

    public IReadOnlyList<TaskItem> GetAll() => _repository.GetAll();

    public TaskItem AddTask(TaskItem task)
    {
        _repository.Add(task);
        _repository.Save();
        _logger.Info($"Task created: #{task.Id} '{task.Title}' ({task.TypeName}, {task.Priority}, due {task.DueDate:yyyy-MM-dd}, assigned to {task.Assignee}).");
        return task;
    }

    /// <summary>
    /// Finds a task by ID using binary search. The repository keeps tasks in ID order,
    /// so the list is already sorted by the search key.
    /// </summary>
    public TaskItem FindById(int id)
    {
        IReadOnlyList<TaskItem> tasks = _repository.GetAll();
        int index = SearchAlgorithms.BinarySearch(tasks.ToList(), id, t => t.Id);
        if (index < 0)
            throw new TaskNotFoundException(id);
        return tasks[index];
    }

    /// <summary>Finds tasks whose title, assignee or type contains the keyword (linear search).</summary>
    public List<TaskItem> Search(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            throw new ArgumentException("Please enter something to search for.");

        string k = keyword.Trim();
        return SearchAlgorithms.LinearSearch(_repository.GetAll(), t =>
            t.Title.Contains(k) ||
            t.Assignee.Contains(k) ||
            t.TypeName.Contains(k));
    }

    public void UpdateStatus(int id, WorkStatus newStatus)
    {
        TaskItem task = FindById(id);
        if (task.Status == newStatus)
            throw new InvalidOperationException($"Task #{id} is already {newStatus}.");

        task.Status = newStatus;
        WorkStatus oldStatus = task.Status;
        _repository.Update(task);
        _repository.Save();
        _logger.Info($"Status updated: #{id} '{task.Title}' {oldStatus} -> {newStatus}.");
    }

    /// <summary>Changes any of the main details. Pass null to keep a value as it is.</summary>
    public void UpdateDetails(int id, string? title, string? assignee, DateTime? dueDate, Priority? priority)
    {
        TaskItem task = FindById(id);
        if (title != null) task.Title = title;
        if (assignee != null) task.Assignee = assignee;
        if (dueDate.HasValue) task.DueDate = dueDate.Value.Date;
        if (priority.HasValue) task.Priority = priority.Value;

        _repository.Update(task);
        _logger.Info($"Task updated: #{id} '{task.Title}'.");
    }

    public void DeleteTask(int id)
    {
        TaskItem task = FindById(id);
        _repository.Delete(id);
        _repository.Save();
        _logger.Info($"Task deleted: #{id} '{task.Title}'.");
    }

    /// <summary>Returns a sorted copy of the tasks. The stored order is not changed.</summary>
    public List<TaskItem> Sort(ISortStrategy strategy, bool useManualSort)
    {
        var copy = _repository.GetAll().ToList();
        if (useManualSort)
            SortAlgorithms.InsertionSort(copy, strategy.Compare);
        else
            copy.Sort(strategy.Compare);
        return copy;
    }

    /// <summary>Times insertion sort against List.Sort on the real task data.</summary>
    public SortComparison CompareSorts(ISortStrategy strategy)
    {
        var watch = Stopwatch.StartNew();
        List<TaskItem> manual = Sort(strategy, useManualSort: true);
        watch.Stop();
        double manualMs = watch.Elapsed.TotalMilliseconds;

        watch.Restart();
        List<TaskItem> builtIn = Sort(strategy, useManualSort: false);
        watch.Stop();
        double builtInMs = watch.Elapsed.TotalMilliseconds;

        bool same = manual.Select(t => t.Id).SequenceEqual(builtIn.Select(t => t.Id));
        return new SortComparison(strategy.Name, manual.Count, manualMs, builtInMs, same);
    }

    public List<TaskItem> GetOverdue(DateTime today) =>
        SearchAlgorithms.LinearSearch(_repository.GetAll(), t => t.IsOverdue(today));

    public List<TaskItem> GetUpcoming(DateTime today, int days) =>
        SearchAlgorithms.LinearSearch(_repository.GetAll(), t => t.IsUpcoming(today, days));

    public int ExportReport(string filePath, DateTime today, int upcomingDays)
    {
        int count = _exporter.Export(_repository.GetAll(), filePath, today, upcomingDays);
        _logger.Info($"Report exported to '{filePath}' with {count} task(s).");
        return count;
    }
}
