using System.Text.Json.Serialization;

namespace TaskTracker.Models;

/// <summary>
/// Abstract base class for every task in the system.
/// The JSON attributes let System.Text.Json save and load the correct
/// derived class (polymorphic serialization) using a "type" field.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(StandardTask), "standard")]
[JsonDerivedType(typeof(BugTask), "bug")]
[JsonDerivedType(typeof(FeatureTask), "feature")]
public abstract class TaskItem
{
    private string _title = string.Empty;
    private string _assignee = "Unassigned";

    public int Id { get; set; }

    public string Title
    {
        get => _title;
        set
        {
            // Encapsulation: the object protects its own data.
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Title cannot be empty.");
            _title = value.Trim();
        }
    }

    public string Assignee
    {
        get => _assignee;
        set => _assignee = string.IsNullOrWhiteSpace(value) ? "Unassigned" : value.Trim();
    }

    public DateTime DueDate { get; set; }
    public Priority Priority { get; set; } = Priority.Medium;
    public WorkStatus Status { get; set; } = WorkStatus.ToDo;
    public DateTime CreatedOn { get; set; } = DateTime.Now;

    /// <summary>Short label for the kind of task. Each subclass gives its own value.</summary>
    [JsonIgnore]
    public abstract string TypeName { get; }

    /// <summary>A task is overdue if it is not done and its due date has passed.</summary>
    public bool IsOverdue(DateTime today) =>
    Status != WorkStatus.Done && DueDate.Date < today.Date;

    /// <summary>A task is upcoming if it is not done and is due within the next <paramref name="days"/> days.</summary>
    public bool IsUpcoming(DateTime today, int days) =>
        Status != WorkStatus.Done &&
        DueDate.Date >= today.Date &&
        DueDate.Date <= today.Date.AddDays(days);

    /// <summary>
    /// One-line description of the task. Subclasses override this to add
    /// their own details (polymorphism).
    /// </summary>
    public virtual string GetDetails() =>
        $"#{Id,-3} {TypeName,-8} {Title,-28} {Priority,-8} Due {DueDate:yyyy-MM-dd}  {Status,-10} {Assignee}";
}
