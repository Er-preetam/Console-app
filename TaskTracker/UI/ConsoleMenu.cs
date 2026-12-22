using TaskTracker.Exceptions;
using TaskTracker.Factories;
using TaskTracker.Interfaces;
using TaskTracker.Models;
using TaskTracker.Services;
using TaskTracker.Strategies;

namespace TaskTracker.UI;

/// <summary>The text menu. It only handles input and output; the work is done by TaskService.</summary>
public class ConsoleMenu
{
    private const int UpcomingDays = 7;

    private readonly TaskService _service;
    private readonly ILogger _logger;
    private readonly string _reportPath;

    public ConsoleMenu(TaskService service, ILogger logger, string reportPath)
    {
        _service = service;
        _logger = logger;
        _reportPath = reportPath;
    }

    public void Run(string startMessage)
    {
        Console.WriteLine("=== Task & Project Tracker ===");
        Console.WriteLine(startMessage);

        bool running = true;
        while (running)
        {
            ShowMenu();
            try
            {
                int choice = InputHelper.ReadInt("Select an option: ", 0, 9);
                Console.WriteLine();
                running = HandleChoice(choice);
            }
            catch (EndOfStreamException)
            {
                running = false; // input closed: exit cleanly
            }
            // Expected problems: show a friendly message and go back to the menu.
            catch (Exception ex) when (ex is TaskNotFoundException or ArgumentException or InvalidOperationException)
            {
                InputHelper.ShowError(ex.Message);
            }
            catch (Exception ex) when (ex is DataStoreException or IOException or UnauthorizedAccessException)
            {
                InputHelper.ShowError("File error: " + ex.Message);
                _logger.Error(ex.ToString());
            }
        }

        _logger.Info("Application closed.");
        Console.WriteLine("Goodbye! Your tasks are saved.");
    }

    private static void ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine("---------------- MENU ----------------");
        Console.WriteLine(" 1. List all tasks");
        Console.WriteLine(" 2. Add a task");
        Console.WriteLine(" 3. Update task status");
        Console.WriteLine(" 4. Edit task details");
        Console.WriteLine(" 5. Delete a task");
        Console.WriteLine(" 6. Search tasks");
        Console.WriteLine(" 7. Sort tasks");
        Console.WriteLine(" 8. Show overdue and upcoming tasks");
        Console.WriteLine(" 9. Export overdue/upcoming report (CSV)");
        Console.WriteLine(" 0. Exit");
    }

    /// <returns>false when the user chooses Exit.</returns>
    private bool HandleChoice(int choice)
    {
        switch (choice)
        {
            case 1: PrintTasks(_service.GetAll(), "All tasks"); break;
            case 2: AddTask(); break;
            case 3: UpdateStatus(); break;
            case 4: EditTask(); break;
            case 5: DeleteTask(); break;
            case 6: SearchTasks(); break;
            case 7: SortTasks(); break;
            case 8: ShowDueTasks(); break;
            case 9: ExportReport(); break;
            case 0: return false;
        }
        return true;
    }

    private void AddTask()
    {
        TaskKind kind = InputHelper.ReadEnum<TaskKind>("Type of task:");
        string title = InputHelper.ReadRequired("Title: ");
        string assignee = InputHelper.ReadLine("Assignee (Enter for Unassigned): ");
        DateTime due = InputHelper.ReadDate($"Due date ({InputHelper.DateFormat}): ")!.Value;
        Priority priority = InputHelper.ReadEnum<Priority>("Priority:");

        TaskItem task = TaskItemFactory.Create(kind, title, assignee, due, priority);

        // Extra details that only some task types have.
        if (task is BugTask bug)
            bug.AffectedArea = InputHelper.ReadRequired("Affected area (e.g. Login page): ");
        else if (task is FeatureTask feature)
            feature.StoryPoints = InputHelper.ReadInt("Story points (1-100): ", 1, 100);

        _service.AddTask(task);
        InputHelper.ShowSuccess($"Task #{task.Id} created.");
    }

    private void UpdateStatus()
    {
        int id = ReadId();
        TaskItem task = _service.FindById(id);
        Console.WriteLine(task.GetDetails());
        WorkStatus status = InputHelper.ReadEnum<WorkStatus>("New status:");
        _service.UpdateStatus(id, status);
        InputHelper.ShowSuccess($"Task #{id} is now {status}.");
    }

    private void EditTask()
    {
        int id = ReadId();
        TaskItem task = _service.FindById(id);
        Console.WriteLine(task.GetDetails());
        Console.WriteLine("Press Enter to keep the current value.");

        string title = InputHelper.ReadLine($"Title [{task.Title}]: ");
        string assignee = InputHelper.ReadLine($"Assignee [{task.Assignee}]: ");
        DateTime? due = InputHelper.ReadDate($"Due date [{task.DueDate:yyyy-MM-dd}]: ", allowBlank: true);
        Priority priority = InputHelper.ReadEnum<Priority>($"Priority [{task.Priority}]:", allowBlank: true);

        _service.UpdateDetails(
            id,
            title.Length > 0 ? title : null,
            assignee.Length > 0 ? assignee : null,
            due,
            priority == default ? null : priority); // default (0) means "keep"

        InputHelper.ShowSuccess($"Task #{id} updated.");
    }

    private void DeleteTask()
    {
        int id = ReadId();
        TaskItem task = _service.FindById(id);
        Console.WriteLine(task.GetDetails());
        if (InputHelper.Confirm("Delete this task?"))
        {
            _service.DeleteTask(id);
            InputHelper.ShowSuccess($"Task #{id} deleted.");
        }
    }

    private void SearchTasks()
    {
        Console.WriteLine("1. Find by ID (binary search)");
        Console.WriteLine("2. Find by keyword in title, assignee or type (linear search)");
        int option = InputHelper.ReadInt("Choose: ", 1, 2);

        if (option == 1)
        {
            TaskItem task = _service.FindById(ReadId());
            PrintTasks(new[] { task }, "Search result");
        }
        else
        {
            string keyword = InputHelper.ReadRequired("Keyword: ");
            PrintTasks(_service.Search(keyword), $"Tasks matching '{keyword}'");
        }
    }

    private void SortTasks()
    {
        Console.WriteLine("1. By priority");
        Console.WriteLine("2. By deadline");
        ISortStrategy strategy = InputHelper.ReadInt("Sort by: ", 1, 2) == 1
            ? new PrioritySortStrategy()
            : new DueDateSortStrategy();

        PrintTasks(_service.Sort(strategy, useManualSort: true), $"Sorted by {strategy.Name} (insertion sort)");

        SortComparison c = _service.CompareSorts(strategy);
        Console.WriteLine();
        Console.WriteLine($"Sort comparison on {c.TaskCount} task(s):");
        Console.WriteLine($"  Manual insertion sort : {c.ManualMs:F4} ms");
        Console.WriteLine($"  Built-in List.Sort    : {c.BuiltInMs:F4} ms");
        Console.WriteLine($"  Same result           : {(c.SameOrder ? "Yes" : "No")}");
    }

    private void ShowDueTasks()
    {
        DateTime today = DateTime.Today;
        PrintTasks(_service.GetOverdue(today), "OVERDUE tasks");
        PrintTasks(_service.GetUpcoming(today, UpcomingDays), $"UPCOMING tasks (next {UpcomingDays} days)");
    }

    private void ExportReport()
    {
        int count = _service.ExportReport(_reportPath, DateTime.Today, UpcomingDays);
        InputHelper.ShowSuccess($"Report with {count} task(s) saved to: {_reportPath}");
    }

    private static int ReadId() => InputHelper.ReadInt("Task ID: ", 1, int.MaxValue);

    private static void PrintTasks(IEnumerable<TaskItem> tasks, string heading)
    {
        Console.WriteLine($"--- {heading} ---");
        int count = 0;
        foreach (TaskItem task in tasks)
        {
            Console.WriteLine(task.GetDetails()); // polymorphism: each type prints its own details
            count++;
        }
        if (count == 0)
            Console.WriteLine("(no tasks)");
    }
}
