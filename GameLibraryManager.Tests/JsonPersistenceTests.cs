using GameLibraryManager.Logging;
using GameLibraryManager.Models;
using GameLibraryManager.Repositories;
using GameLibraryManager.Services;

namespace GameLibraryManager.Tests;

public class JsonPersistenceTests : IDisposable
{
    private readonly string _directory;
    private readonly string _playersFile;
    private readonly EntityFactory _factory = new();

    public JsonPersistenceTests()
    {
        _directory = Path.Combine(Path.GetTempPath(), "GameLibraryTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_directory);
        _playersFile = Path.Combine(_directory, "players.json");
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, true);
        }
    }

    [Fact]
    public void SaveThenLoad_PreservesAllRecords()
    {
        var writer = new JsonRepository<Player>(_playersFile, new NullLogger());
        writer.Load();
        writer.Add(_factory.CreatePlayer(0, "alice", "Alice Adams", "alice@example.com"));
        writer.Add(_factory.CreatePlayer(0, "bobby", "Bob Brown", "bob@example.com"));
        writer.Save();

        var reader = new JsonRepository<Player>(_playersFile, new NullLogger());
        reader.Load();

        IReadOnlyList<Player> loaded = reader.GetAll();
        Assert.Equal(2, loaded.Count);
        Assert.Equal("alice", loaded[0].Username);
        Assert.Equal("bob@example.com", loaded[1].Email);
    }

    [Fact]
    public void Load_MissingFile_CreatesEmptyFile()
    {
        var repository = new JsonRepository<Player>(_playersFile, new NullLogger());

        repository.Load();

        Assert.True(File.Exists(_playersFile));
        Assert.Empty(repository.GetAll());
    }

    [Fact]
    public void Load_EmptyFile_StartsWithNoRecords()
    {
        File.WriteAllText(_playersFile, string.Empty);
        var repository = new JsonRepository<Player>(_playersFile, new NullLogger());

        repository.Load();

        Assert.Empty(repository.GetAll());
        Assert.False(repository.RecoveredFromCorruption);
    }

    [Fact]
    public void Load_CorruptedFile_RecoversAndKeepsBackup()
    {
        File.WriteAllText(_playersFile, "{ this is not valid json");
        var repository = new JsonRepository<Player>(_playersFile, new NullLogger());

        repository.Load();

        Assert.Empty(repository.GetAll());
        Assert.True(repository.RecoveredFromCorruption);
        Assert.Single(Directory.GetFiles(_directory, "*.bak"));
    }

    [Fact]
    public void Load_DuplicateIdsInFile_KeepsOnlyFirstRecord()
    {
        const string json = """
            [
              { "Id": 1, "Username": "alice", "FullName": "Alice A", "Email": "alice@example.com" },
              { "Id": 1, "Username": "clone", "FullName": "Clone C", "Email": "clone@example.com" }
            ]
            """;
        File.WriteAllText(_playersFile, json);
        var repository = new JsonRepository<Player>(_playersFile, new NullLogger());

        repository.Load();

        Player only = Assert.Single(repository.GetAll());
        Assert.Equal("alice", only.Username);
    }
}
