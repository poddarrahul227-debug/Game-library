namespace GameLibraryManager.Interfaces;

/// <summary>Abstraction for activity logging.</summary>
public interface IActivityLogger
{
    void Info(string message);
    void Warning(string message);
    void Error(string message, Exception? exception = null);
}
