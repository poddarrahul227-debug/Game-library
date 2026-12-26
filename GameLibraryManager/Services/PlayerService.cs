using GameLibraryManager.Exceptions;
using GameLibraryManager.Interfaces;
using GameLibraryManager.Models;
using GameLibraryManager.Utilities;

namespace GameLibraryManager.Services;

/// <summary>Business logic for registering and managing players.</summary>
public class PlayerService
{
    private readonly IRepository<Player> _players;
    private readonly IRepository<PlayerStatistics> _statistics;
    private readonly IEntityFactory _factory;
    private readonly IActivityLogger _logger;

    public PlayerService(
        IRepository<Player> players,
        IRepository<PlayerStatistics> statistics,
        IEntityFactory factory,
        IActivityLogger logger)
    {
        _players = players;
        _statistics = statistics;
        _factory = factory;
        _logger = logger;
    }

    /// <summary>Registers a player with an automatically generated unique ID.</summary>
    public Player Register(string? username, string? fullName, string? email)
    {
        Player player = _factory.CreatePlayer(_players.GetNextId(), username, fullName, email, DateTime.Now);
        return RegisterPlayer(player);
    }

    /// <summary>Adds an already built player. Duplicate IDs and duplicate usernames are rejected.</summary>
    public Player RegisterPlayer(Player player)
    {
        EnsureUsernameAvailable(player.Username, player.Id);

        _players.Add(player);
        _players.Save();
        _logger.Info($"Player registered: ID={player.Id}, Username='{player.Username}'.");
        return player;
    }

    public IReadOnlyList<Player> GetActivePlayers() =>
        _players.GetAll().Where(p => !p.IsArchived).ToList();

    public int CountArchived() => _players.GetAll().Count(p => p.IsArchived);

    /// <summary>Finds a player by ID using binary search. Archived players are hidden unless requested.</summary>
    public Player? FindById(int id, bool includeArchived = false)
    {
        Player? player = _players.GetById(id);
        return player != null && (includeArchived || !player.IsArchived) ? player : null;
    }

    public Player GetExisting(int id) =>
        FindById(id) ?? throw new EntityNotFoundException($"Player with ID {id} was not found.");

    /// <summary>Linear search for active players whose username contains the search text.</summary>
    public IReadOnlyList<Player> SearchByUsername(string? term)
    {
        string text = Validator.RequireText(term, "Search text");
        IReadOnlyList<Player> active = GetActivePlayers();
        return SearchAlgorithms.LinearSearchAll(
            active, p => p.Username.Contains(text, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Updates any of the supplied fields. Null or blank values keep the current value.</summary>
    public Player UpdatePlayer(int id, string? username, string? fullName, string? email)
    {
        Player player = GetExisting(id);

        string newUsername = string.IsNullOrWhiteSpace(username) ? player.Username : Validator.ValidateUsername(username);
        string newFullName = string.IsNullOrWhiteSpace(fullName) ? player.FullName : Validator.RequireText(fullName, "Full name");
        string newEmail = string.IsNullOrWhiteSpace(email) ? player.Email : Validator.ValidateEmail(email);

        if (!string.Equals(newUsername, player.Username, StringComparison.OrdinalIgnoreCase))
        {
            EnsureUsernameAvailable(newUsername, player.Id);
        }

        player.Username = newUsername;
        player.FullName = newFullName;
        player.Email = newEmail;

        _players.Update(player);
        _players.Save();
        _logger.Info($"Player updated: ID={player.Id}, Username='{player.Username}'.");
        return player;
    }

    /// <summary>Soft delete: the record and its statistics are kept but hidden.</summary>
    public void ArchivePlayer(int id)
    {
        Player player = GetExisting(id);
        player.IsArchived = true;

        _players.Update(player);
        _players.Save();
        _logger.Info($"Player archived: ID={player.Id}, Username='{player.Username}'.");
    }

    /// <summary>Permanent delete. Refused when statistics still reference the player.</summary>
    public void DeletePlayer(int id)
    {
        Player player = _players.GetById(id)
            ?? throw new EntityNotFoundException($"Player with ID {id} was not found.");

        if (_statistics.GetAll().Any(s => s.PlayerId == id))
        {
            throw new ValidationException(
                $"Player '{player.Username}' has recorded statistics and cannot be deleted. Archive instead.");
        }

        _players.Remove(id);
        _players.Save();
        _logger.Info($"Player deleted: ID={player.Id}, Username='{player.Username}'.");
    }

    /// <summary>Usernames stay reserved even for archived players.</summary>
    private void EnsureUsernameAvailable(string username, int excludeId)
    {
        IReadOnlyList<Player> all = _players.GetAll();
        int index = SearchAlgorithms.LinearSearch(
            all, p => p.Id != excludeId && string.Equals(p.Username, username, StringComparison.OrdinalIgnoreCase));

        if (index >= 0)
        {
            throw new DuplicateEntityException($"The username '{username}' is already taken.");
        }
    }
}
