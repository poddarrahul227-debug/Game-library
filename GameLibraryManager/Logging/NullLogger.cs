using GameLibraryManager.Interfaces;

namespace GameLibraryManager.Logging;

/// <summary>Logger that discards everything (used in unit tests).</summary>
public class NullLogger : IActivityLogger
{
    public void Info(string message) { }
    public void Warning(string message) { }
    public void Error(string message, Exception? exception = null) { }
}
