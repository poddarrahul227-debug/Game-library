using GameLibraryManager.Interfaces;

namespace GameLibraryManager.Repositories;

/// <summary>Repository that never touches the disk. Used by the unit tests.</summary>
public class InMemoryRepository<T> : RepositoryBase<T> where T : class, IEntity
{
}
