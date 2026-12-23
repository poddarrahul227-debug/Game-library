namespace GameLibraryManager.Interfaces;

/// <summary>Contract for every record stored in a repository.</summary>
public interface IEntity
{
    int Id { get; set; }
    bool IsArchived { get; set; }
}
