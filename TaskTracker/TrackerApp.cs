using TaskTracker.Logging;
using TaskTracker.Reports;
using TaskTracker.Repositories;
using TaskTracker.Services;
using TaskTracker.UI;

namespace TaskTracker;

/// <summary>
/// Builds all the objects the app needs and connects them together,
/// so that Program.cs can stay very small.
/// </summary>
public static class TrackerApp
{
    public static void Start(string baseFolder)
    {
        string dataFolder = Path.Combine(baseFolder, "Data");

        FileLogger logger = FileLogger.Instance;
        logger.LogFilePath = Path.Combine(dataFolder, "log.txt");
        logger.Info("Application started.");

        var repository = new JsonTaskRepository(Path.Combine(dataFolder, "tasks.json"), logger);
        repository.Load();

        var service = new TaskService(repository, logger, new CsvReportExporter());
        var menu = new ConsoleMenu(service, logger, Path.Combine(dataFolder, "report.csv"));
        menu.Run(repository.LoadMessage);
    }
}
