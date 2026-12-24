using GameLibraryManager.Exceptions;
using GameLibraryManager.Interfaces;
using GameLibraryManager.Utilities;

namespace GameLibraryManager.Repositories;

/// <summary>
/// Shared in-memory collection logic. Items are always kept sorted by Id
/// so that lookups can use binary search.
/// </summary>
public abstract class RepositoryBase<T> : IRepository<T> where T : class, IEntity
{
    protected readonly List<T> Items = new();

    private string EntityName => typeof(T).Name;

    public IReadOnlyList<T> GetAll() => Items.ToList();

    public T? GetById(int id)
    {
        int index = SearchAlgorithms.BinarySearch(Items, id, item => item.Id);
        return index >= 0 ? Items[index] : null;
    }

    public bool Exists(int id) => GetById(id) != null;

    public virtual void Add(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        if (entity.Id <= 0)
        {
            entity.Id = GetNextId();
        }
        else if (Exists(entity.Id))
        {
            throw new DuplicateEntityException($"A {EntityName} with ID {entity.Id} already exists.");
        }

        Items.Add(entity);
        SortById();
    }

    public virtual void Update(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        int index = SearchAlgorithms.BinarySearch(Items, entity.Id, item => item.Id);
        if (index < 0)
        {
            throw new EntityNotFoundException($"{EntityName} with ID {entity.Id} was not found.");
        }

        Items[index] = entity;
    }

    public virtual bool Remove(int id)
    {
        int index = SearchAlgorithms.BinarySearch(Items, id, item => item.Id);
        if (index < 0)
        {
            return false;
        }

        Items.RemoveAt(index);
        return true;
    }

    public int GetNextId() => Items.Count == 0 ? 1 : Items.Max(item => item.Id) + 1;

    public virtual void Load() { }

    public virtual void Save() { }

    protected void SortById() => Items.Sort((a, b) => a.Id.CompareTo(b.Id));
}
