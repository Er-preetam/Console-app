namespace TaskTracker.Models;

/// <summary>A task that adds a new feature. Adds an effort estimate in story points.</summary>
public class FeatureTask : TaskItem
{
    private int _storyPoints = 1;

    public int StoryPoints
    {
        get => _storyPoints;
        set
        {
            if (value < 1 || value > 100)
                throw new ArgumentOutOfRangeException(nameof(StoryPoints), "Story points must be between 1 and 100.");
            _storyPoints = value;
        }
    }

    public override string TypeName => "Feature";

    public override string GetDetails() => base.GetDetails() + $"  ({StoryPoints} pts)";
}
