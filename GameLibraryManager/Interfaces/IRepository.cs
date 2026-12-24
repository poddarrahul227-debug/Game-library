namespace GameLibraryManager.Interfaces;

/// <summary>Generic data-access abstraction (Repository pattern).</summary>
public interface IRepository<T> where T : class, IEntity
{
    IReadOnlyList<T> GetAll();
    T? GetById(int id);
    bool Exists(int id);
    void Add(T entity);
    void Update(T entity);
    bool Remove(int id);
    int GetNextId();
    void Load();
    void Save();
}
