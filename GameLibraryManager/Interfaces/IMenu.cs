namespace GameLibraryManager.Interfaces;

/// <summary>A console menu that can be run until the user leaves it.</summary>
public interface IMenu
{
    string Title { get; }
    void Run();
}
