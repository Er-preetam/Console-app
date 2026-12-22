using TaskTracker.Factories;
using TaskTracker.Models;

namespace TaskTracker.Tests;

public class FactoryTests
{
    [Theory]
    [InlineData(TaskKind.Standard, typeof(StandardTask))]
    [InlineData(TaskKind.Bug, typeof(BugTask))]
    [InlineData(TaskKind.Feature, typeof(FeatureTask))]
    public void Create_ReturnsCorrectSubclass(TaskKind kind, Type expectedType)
    {
        TaskItem task = TaskItemFactory.Create(kind, "Test", "Hemant", new DateTime(2026, 12, 20), Priority.High);

        Assert.IsType(expectedType, task);
        Assert.Equal(WorkStatus.ToDo, task.Status);
        Assert.Equal(Priority.High, task.Priority);
    }

    [Fact]
    public void Create_WithEmptyTitle_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            TaskItemFactory.Create(TaskKind.Standard, "   ", "Hemant", DateTime.Today, Priority.Low));
    }
}
