namespace TaskTracker.Interfaces;

/// <summary>
/// Repository pattern: a generic interface that hides how records are stored.
/// The rest of the app does not know (or care) that the data lives in a JSON file.
/// </summary>
public interface IRepository<T>
{
    IReadOnlyList<T> GetAll();
    T? GetById(int id);
    void Add(T item);
    void Update(T item);
    bool Delete(int id);
    void Load();
    void Save();
}
