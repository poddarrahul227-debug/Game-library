using GameLibraryManager.Interfaces;

namespace GameLibraryManager.Logging;

/// <summary>Appends timestamped activity lines to a persistent TXT file.</summary>
public class FileLogger : IActivityLogger
{
    private readonly string _filePath;
    private readonly object _lock = new();
    private bool _warningShown;

    public FileLogger(string filePath)
    {
        _filePath = filePath;

        try
        {
            string? directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ShowWarningOnce(ex);
        }
    }

    public void Info(string message) => Write("INFO", message);

    public void Warning(string message) => Write("WARN", message);

    public void Error(string message, Exception? exception = null)
    {
        string full = exception == null
            ? message
            : $"{message} | {exception.GetType().Name}: {exception.Message}";
        Write("ERROR", full);
    }

    private void Write(string level, string message)
    {
        string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {level,-5} | {message}{Environment.NewLine}";

        lock (_lock)
        {
            try
            {
                File.AppendAllText(_filePath, line);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                ShowWarningOnce(ex);
            }
        }
    }

    private void ShowWarningOnce(Exception ex)
    {
        if (_warningShown)
        {
            return;
        }

        _warningShown = true;
        Console.Error.WriteLine($"Warning: the activity log file could not be used ({ex.Message}).");
    }
}
