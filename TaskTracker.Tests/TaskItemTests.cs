using TaskTracker.Models;

namespace TaskTracker.Tests;

public class TaskItemTests
{
    private static readonly DateTime Today = new(2026, 12, 12);

    [Fact]
    public void IsOverdue_TrueWhenPastDueAndNotDone()
    {
        TaskItem task = TestData.Task(1, Priority.High, "2026-12-10");
        Assert.True(task.IsOverdue(Today));
    }

    [Fact]
    public void IsOverdue_FalseWhenDone()
    {
        TaskItem task = TestData.Task(1, Priority.High, "2026-12-10", WorkStatus.Done);
        Assert.False(task.IsOverdue(Today));
    }

    [Fact]
    public void IsUpcoming_TrueOnlyInsideWindow()
    {
        Assert.True(TestData.Task(1, Priority.Low, "2026-12-19").IsUpcoming(Today, 7));
        Assert.False(TestData.Task(2, Priority.Low, "2026-12-20").IsUpcoming(Today, 7));
    }

    [Fact]
    public void GetDetails_IsOverriddenBySubclasses()
    {
        TaskItem bug = new BugTask { Id = 1, Title = "Crash", AffectedArea = "Login" };
        TaskItem feature = new FeatureTask { Id = 2, Title = "Export", StoryPoints = 3 };

        Assert.Contains("area: Login", bug.GetDetails());
        Assert.Contains("3 pts", feature.GetDetails());
    }

    [Fact]
    public void StoryPoints_OutOfRange_Throws()
    {
        var feature = new FeatureTask();
        Assert.Throws<ArgumentOutOfRangeException>(() => feature.StoryPoints = 0);
    }
}
