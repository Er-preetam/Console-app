using TaskTracker.Algorithms;
using TaskTracker.Models;
using TaskTracker.Strategies;

namespace TaskTracker.Tests;

public class AlgorithmTests
{
    [Fact]
    public void InsertionSort_ByPriority_PutsHighestFirst()
    {
        var tasks = new List<TaskItem>
        {
            TestData.Task(1, Priority.Low, "2026-12-20"),
            TestData.Task(2, Priority.Critical, "2026-12-25"),
            TestData.Task(3, Priority.Medium, "2026-12-15"),
            TestData.Task(4, Priority.Critical, "2026-12-10")
        };

        SortAlgorithms.InsertionSort(tasks, new PrioritySortStrategy().Compare);

        // Critical (earlier date first), then Medium, then Low.
        Assert.Equal(new[] { 4, 2, 3, 1 }, tasks.Select(t => t.Id));
    }

    [Fact]
    public void InsertionSort_GivesSameResultAsBuiltInSort()
    {
        var random = new Random(42);
        var manual = new List<TaskItem>();
        for (int i = 1; i <= 200; i++)
            manual.Add(TestData.Task(i, (Priority)random.Next(1, 5), DateTime.Today.AddDays(random.Next(-30, 30)).ToString("yyyy-MM-dd")));
        var builtIn = manual.ToList();
        var strategy = new DueDateSortStrategy();

        SortAlgorithms.InsertionSort(manual, strategy.Compare);
        builtIn.Sort(strategy.Compare);

        Assert.Equal(builtIn.Select(t => t.Id), manual.Select(t => t.Id));
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(5, 2)]
    [InlineData(9, 4)]
    [InlineData(4, -1)]   // not in the list
    [InlineData(100, -1)] // bigger than everything
    public void BinarySearch_FindsIndexOrReturnsMinusOne(int id, int expectedIndex)
    {
        var tasks = new[] { 1, 3, 5, 7, 9 }
            .Select(i => TestData.Task(i, Priority.Low, "2026-12-20"))
            .ToList();

        int index = SearchAlgorithms.BinarySearch(tasks, id, t => t.Id);

        Assert.Equal(expectedIndex, index);
    }

    [Fact]
    public void LinearSearch_ReturnsAllMatches()
    {
        var tasks = new List<TaskItem>
        {
            TestData.Task(1, Priority.Low, "2026-12-20"),
            TestData.Task(2, Priority.High, "2026-12-20"),
            TestData.Task(3, Priority.High, "2026-12-20")
        };

        List<TaskItem> result = SearchAlgorithms.LinearSearch(tasks, t => t.Priority == Priority.High);

        Assert.Equal(new[] { 2, 3 }, result.Select(t => t.Id));
    }
}
