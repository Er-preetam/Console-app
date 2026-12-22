namespace TaskTracker.Models;

/// <summary>A task that fixes a bug. Adds the area of the system that is affected.</summary>
public class BugTask : TaskItem
{
    public string AffectedArea { get; set; } = "General";

    public override string TypeName => "Bug";

    public override string GetDetails() => base.GetDetails() + $"  (area: {AffectedArea})";
}
