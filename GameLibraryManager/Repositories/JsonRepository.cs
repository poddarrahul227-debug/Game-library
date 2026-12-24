using System.Text.Json;
using GameLibraryManager.Exceptions;
using GameLibraryManager.Interfaces;

namespace GameLibraryManager.Repositories;

/// <summary>
/// Repository persisted to a JSON file with System.Text.Json.
/// Handles missing, empty and corrupted files as well as file access errors.
/// </summary>
public class JsonRepository<T> : RepositoryBase<T> where T : class, IEntity
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private readonly string _filePath;
    private readonly IActivityLogger _logger;

    public JsonRepository(string filePath, IActivityLogger logger)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("A file path is required.", nameof(filePath));
        }

        _filePath = filePath;
        _logger = logger;
    }

    /// <summary>True when the data file was corrupted and had to be replaced during Load.</summary>
    public bool RecoveredFromCorruption { get; private set; }

    public string FilePath => _filePath;

    private string FileName => Path.GetFileName(_filePath);

    public override void Load()
    {
        RecoveredFromCorruption = false;

        try
        {
            string? directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            if (!File.Exists(_filePath))
            {
                Items.Clear();
                _logger.Info($"{FileName} was not found. A new empty data file will be created.");
                Save();
                return;
            }

            string json = File.ReadAllText(_filePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                Items.Clear();
                _logger.Warning($"{FileName} was empty. Starting with no records.");
                Save();
                return;
            }

            List<T?>? loaded = JsonSerializer.Deserialize<List<T?>>(json, JsonOptions);
            ReplaceItems(loaded);
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException or InvalidOperationException or NotSupportedException)
        {
            HandleCorruptedFile(ex);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger.Error($"Could not read {FileName}", ex);
            throw new DataPersistenceException($"Could not read '{FileName}': {ex.Message}", ex);
        }
    }

    public override void Save()
    {
        try
        {
            string json = JsonSerializer.Serialize(Items, JsonOptions);
            string tempPath = _filePath + ".tmp";

            // Write to a temporary file first so a crash cannot leave a half-written data file.
            File.WriteAllText(tempPath, json);
            File.Move(tempPath, _filePath, true);

            _logger.Info($"Data saved: {FileName} ({Items.Count} record(s)).");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger.Error($"Could not save {FileName}", ex);
            throw new DataPersistenceException($"Could not save '{FileName}': {ex.Message}", ex);
        }
    }

    private void ReplaceItems(List<T?>? loaded)
    {
        Items.Clear();
        if (loaded == null)
        {
            return;
        }

        var unique = new Dictionary<int, T>();
        foreach (T? item in loaded)
        {
            if (item is null || item.Id <= 0 || !unique.TryAdd(item.Id, item))
            {
                _logger.Warning($"A null, invalid or duplicate-ID record in {FileName} was skipped.");
            }
        }

        Items.AddRange(unique.Values);
        SortById();
        _logger.Info($"Loaded {Items.Count} record(s) from {FileName}.");
    }

    private void HandleCorruptedFile(Exception ex)
    {
        _logger.Error($"{FileName} is corrupted and could not be parsed", ex);
        RecoveredFromCorruption = true;
        Items.Clear();

        try
        {
            string backupPath = $"{_filePath}.corrupt_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
            File.Copy(_filePath, backupPath, true);
            _logger.Warning($"A backup of the corrupted file was saved as {Path.GetFileName(backupPath)}.");
        }
        catch (Exception backupEx) when (backupEx is IOException or UnauthorizedAccessException)
        {
            _logger.Error("Could not back up the corrupted file", backupEx);
        }

        Save();
    }
}
