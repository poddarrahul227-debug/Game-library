using GameLibraryManager.Exceptions;
using GameLibraryManager.Interfaces;
using GameLibraryManager.Models;
using GameLibraryManager.Utilities;

namespace GameLibraryManager.Services;

/// <summary>Business logic for managing the game library.</summary>
public class GameService
{
    private readonly IRepository<Game> _games;
    private readonly IRepository<PlayerStatistics> _statistics;
    private readonly IEntityFactory _factory;
    private readonly IActivityLogger _logger;

    public GameService(
        IRepository<Game> games,
        IRepository<PlayerStatistics> statistics,
        IEntityFactory factory,
        IActivityLogger logger)
    {
        _games = games;
        _statistics = statistics;
        _factory = factory;
        _logger = logger;
    }

    /// <summary>Creates a game with an automatically generated unique ID.</summary>
    public Game AddGame(string? name, string? genre, int releaseYear, string? description)
    {
        Game game = _factory.CreateGame(_games.GetNextId(), name, genre, releaseYear, description);
        return RegisterGame(game);
    }

    /// <summary>Adds an already built game. Duplicate IDs and duplicate names are rejected.</summary>
    public Game RegisterGame(Game game)
    {
        EnsureNameAvailable(game.Name, game.Id);

        _games.Add(game);
        _games.Save();
        _logger.Info($"Game created: ID={game.Id}, Name='{game.Name}', Genre='{game.Genre}', Year={game.ReleaseYear}.");
        return game;
    }

    public IReadOnlyList<Game> GetActiveGames() =>
        _games.GetAll().Where(g => !g.IsArchived).ToList();

    public int CountArchived() => _games.GetAll().Count(g => g.IsArchived);

    /// <summary>Finds a game by ID using binary search. Archived games are hidden unless requested.</summary>
    public Game? FindById(int id, bool includeArchived = false)
    {
        Game? game = _games.GetById(id);
        return game != null && (includeArchived || !game.IsArchived) ? game : null;
    }

    public Game GetExisting(int id) =>
        FindById(id) ?? throw new EntityNotFoundException($"Game with ID {id} was not found.");

    /// <summary>Linear search for active games whose name contains the search text.</summary>
    public IReadOnlyList<Game> SearchByName(string? term)
    {
        string text = Validator.RequireText(term, "Search text");
        IReadOnlyList<Game> active = GetActiveGames();
        return SearchAlgorithms.LinearSearchAll(
            active, g => g.Name.Contains(text, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Updates any of the supplied fields. Null or blank values keep the current value.</summary>
    public Game UpdateGame(int id, string? name, string? genre, int? releaseYear, string? description)
    {
        Game game = GetExisting(id);

        string newName = string.IsNullOrWhiteSpace(name) ? game.Name : Validator.RequireText(name, "Game name");
        string newGenre = string.IsNullOrWhiteSpace(genre) ? game.Genre : Validator.RequireText(genre, "Genre", 50);
        int newYear = releaseYear.HasValue ? Validator.ValidateReleaseYear(releaseYear.Value) : game.ReleaseYear;
        string newDescription = string.IsNullOrWhiteSpace(description)
            ? game.Description
            : Validator.OptionalText(description, "Description");

        if (!string.Equals(newName, game.Name, StringComparison.OrdinalIgnoreCase))
        {
            EnsureNameAvailable(newName, game.Id);
        }

        game.Name = newName;
        game.Genre = newGenre;
        game.ReleaseYear = newYear;
        game.Description = newDescription;

        _games.Update(game);
        _games.Save();
        _logger.Info($"Game updated: ID={game.Id}, Name='{game.Name}'.");
        return game;
    }

    /// <summary>Soft delete: the record is kept (and its statistics preserved) but hidden.</summary>
    public void ArchiveGame(int id)
    {
        Game game = GetExisting(id);
        game.IsArchived = true;

        _games.Update(game);
        _games.Save();
        _logger.Info($"Game archived: ID={game.Id}, Name='{game.Name}'.");
    }

    /// <summary>Permanent delete. Refused when statistics still reference the game.</summary>
    public void DeleteGame(int id)
    {
        Game game = _games.GetById(id)
            ?? throw new EntityNotFoundException($"Game with ID {id} was not found.");

        if (_statistics.GetAll().Any(s => s.GameId == id))
        {
            throw new ValidationException(
                $"Game '{game.Name}' has recorded statistics and cannot be deleted. Archive it instead.");
        }

        _games.Remove(id);
        _games.Save();
        _logger.Info($"Game deleted: ID={game.Id}, Name='{game.Name}'.");
    }

    private void EnsureNameAvailable(string name, int excludeId)
    {
        IReadOnlyList<Game> all = _games.GetAll();
        int index = SearchAlgorithms.LinearSearch(
            all, g => g.Id != excludeId && string.Equals(g.Name, name, StringComparison.OrdinalIgnoreCase));

        if (index >= 0)
        {
            throw new DuplicateEntityException($"A game named '{name}' already exists.");
        }
    }
}
