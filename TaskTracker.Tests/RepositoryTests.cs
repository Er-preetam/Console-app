using TaskTracker.Models;
using TaskTracker.Repositories;

namespace TaskTracker.Tests;

public class RepositoryTests
{
    [Fact]
    public void SaveThenLoad_KeepsTasksAndTheirTypes()
    {
        string path = TestData.TempFile("tasks.json");
        var repo = new JsonTaskRepository(path, new FakeLogger());
        repo.Load();
        repo.Add(new BugTask { Title = "Crash", AffectedArea = "Login", Priority = Priority.Critical, DueDate = new DateTime(2026, 12, 20) });
        repo.Add(new FeatureTask { Title = "Export", StoryPoints = 5, DueDate = new DateTime(2026, 12, 25) });
        repo.Save();

        var reloaded = new JsonTaskRepository(path, new FakeLogger());
        reloaded.Load();

        Assert.Equal(2, reloaded.GetAll().Count);
        BugTask bug = Assert.IsType<BugTask>(reloaded.GetById(1));
        Assert.Equal("Login", bug.AffectedArea);
        Assert.Equal(Priority.Critical, bug.Priority);
        Assert.IsType<FeatureTask>(reloaded.GetById(2));
    }

    [Fact]
    public void Add_GivesEachTaskAUniqueId()
    {
        var repo = new JsonTaskRepository(TestData.TempFile("tasks.json"), new FakeLogger());
        repo.Load();
        repo.Add(new StandardTask { Title = "A" });
        repo.Add(new StandardTask { Title = "B" });
        repo.Delete(1);
        repo.Add(new StandardTask { Title = "C" });

        Assert.Equal(new[] { 2, 3 }, repo.GetAll().Select(t => t.Id));
    }

    [Fact]
    public void Load_MissingFile_StartsEmptyWithoutCrashing()
    {
        var repo = new JsonTaskRepository(TestData.TempFile("does-not-exist.json"), new FakeLogger());

        repo.Load();

        Assert.Empty(repo.GetAll());
    }

    [Fact]
    public void Load_MalformedFile_StartsEmptyAndBacksUpFile()
    {
        string path = TestData.TempFile("tasks.json");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, "{ this is not valid json ");
        var logger = new FakeLogger();
        var repo = new JsonTaskRepository(path, logger);

        repo.Load();

        Assert.Empty(repo.GetAll());
        Assert.True(File.Exists(path + ".corrupt.bak"));
        Assert.Contains(logger.Messages, m => m.StartsWith("ERROR"));
    }
}
