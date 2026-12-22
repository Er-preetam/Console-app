using System.Text.Json;
using System.Text.Json.Serialization;
using TaskTracker.Exceptions;
using TaskTracker.Interfaces;
using TaskTracker.Models;

namespace TaskTracker.Repositories;

/// <summary>
/// Stores tasks in a List&lt;TaskItem&gt; in memory and saves them to a JSON file.
/// Handles a missing file (start empty) and a malformed file (back it up, start empty).
/// </summary>
public class JsonTaskRepository : IRepository<TaskItem>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() } // save "High" instead of 3
    };

    private readonly string _filePath;
    private readonly ILogger _logger;
    private List<TaskItem> _tasks = new();

    public JsonTaskRepository(string filePath, ILogger logger)
    {
        _filePath = filePath;
        _logger = logger;
    }

    /// <summary>A message about the last load, shown to the user at start-up.</summary>
    public string LoadMessage { get; private set; } = string.Empty;

    public IReadOnlyList<TaskItem> GetAll() => _tasks.AsReadOnly();

    public TaskItem? GetById(int id) => _tasks.FirstOrDefault(t => t.Id == id);

    public void Add(TaskItem item)
    {
        // Give the new task the next ID.
        item.Id = _tasks.Count + 1;
        _tasks.Add(item);
    }

    public void Update(TaskItem item)
    {
        int index = _tasks.FindIndex(t => t.Id == item.Id);
        if (index < 0)
            throw new TaskNotFoundException(item.Id);
        _tasks[index] = item;
    }

    public bool Delete(int id) => _tasks.RemoveAll(t => t.Id == id) > 0;

    public void Load()
    {
        _tasks = new List<TaskItem>();

        if (!File.Exists(_filePath))
        {
            LoadMessage = "No data file found. Starting with an empty task list.";
            _logger.Info($"Data file '{_filePath}' not found. Started with no tasks.");
            return;
        }

        try
        {
            string json = File.ReadAllText(_filePath);
            List<TaskItem>? loaded = string.IsNullOrWhiteSpace(json)
                ? new List<TaskItem>()
                : JsonSerializer.Deserialize<List<TaskItem>>(json, JsonOptions);

            // Skip null entries and duplicate IDs so every ID stays unique.
            var seen = new HashSet<int>();
            foreach (TaskItem? task in loaded ?? new List<TaskItem>())
            {
                if (task != null && seen.Add(task.Id))
                    _tasks.Add(task);
                else
                    _logger.Error("Skipped an empty or duplicate task while loading.");
            }

            // Keep the list ordered by ID so binary search by ID works.
            _tasks.Sort((a, b) => a.Id.CompareTo(b.Id));
            LoadMessage = $"Loaded {_tasks.Count} task(s).";
            _logger.Info($"Loaded {_tasks.Count} task(s) from '{_filePath}'.");
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException or NotSupportedException)
        {
            // Malformed data: keep a copy of the bad file so nothing is lost, then start fresh.
            string backup = _filePath + ".corrupt.bak";
            try { File.Copy(_filePath, backup, overwrite: true); } catch (IOException) { }
            _tasks = new List<TaskItem>();
            LoadMessage = $"The data file was malformed and has been backed up to '{Path.GetFileName(backup)}'. Starting with an empty list.";
            _logger.Error($"Malformed data file '{_filePath}': {ex.Message}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _tasks = new List<TaskItem>();
            LoadMessage = $"Could not read the data file ({ex.Message}). Starting with an empty list.";
            _logger.Error($"Could not read '{_filePath}': {ex.Message}");
        }
    }

    public void Save()
    {
        try
        {
            string? folder = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(folder))
                Directory.CreateDirectory(folder);

            string json = JsonSerializer.Serialize(_tasks, JsonOptions);
            File.WriteAllText(_filePath, json);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger.Error($"Could not save to '{_filePath}': {ex.Message}");
            throw new DataStoreException("Could not save tasks to file.", ex);
        }
    }
}
