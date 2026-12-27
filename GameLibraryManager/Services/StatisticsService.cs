using GameLibraryManager.Exceptions;
using GameLibraryManager.Interfaces;
using GameLibraryManager.Models;
using GameLibraryManager.Utilities;

namespace GameLibraryManager.Services;

/// <summary>Business logic for player/game statistics and their relationships.</summary>
public class StatisticsService
{
    private readonly IRepository<PlayerStatistics> _statistics;
    private readonly IRepository<Player> _players;
    private readonly IRepository<Game> _games;
    private readonly IEntityFactory _factory;
    private readonly IActivityLogger _logger;

    public StatisticsService(
        IRepository<PlayerStatistics> statistics,
        IRepository<Player> players,
        IRepository<Game> games,
        IEntityFactory factory,
        IActivityLogger logger)
    {
        _statistics = statistics;
        _players = players;
        _games = games;
        _factory = factory;
        _logger = logger;
    }

    /// <summary>Creates the first statistics record for a player/game pair.</summary>
    public PlayerStatistics RecordStatistics(int playerId, int gameId, double hours, int highScore, DateTime? lastPlayed = null)
    {
        EnsurePlayerAndGameExist(playerId, gameId);

        if (FindStatistics(playerId, gameId) != null)
        {
            throw new DuplicateEntityException(
                $"Statistics already exist for player {playerId} and game {gameId}. Use update instead.");
        }

        PlayerStatistics stats = _factory.CreateStatistics(
            _statistics.GetNextId(), playerId, gameId, hours, highScore, lastPlayed);

        _statistics.Add(stats);
        _statistics.Save();
        _logger.Info($"Statistics created: ID={stats.Id}, Player={playerId}, Game={gameId}, Hours={stats.TotalHoursPlayed:F1}, HighScore={stats.HighScore}.");
        return stats;
    }

    /// <summary>Replaces the stored values of an existing statistics record.</summary>
    public PlayerStatistics UpdateStatistics(int playerId, int gameId, double hours, int highScore, DateTime lastPlayed)
    {
        EnsurePlayerAndGameExist(playerId, gameId);
        PlayerStatistics stats = GetExistingStatistics(playerId, gameId);

        // Validate everything first so a failure cannot leave the record half-updated.
        double newHours = Validator.ValidateHours(hours);
        int newScore = Validator.ValidateScore(highScore);
        DateTime newDate = Validator.ValidateNotFuture(lastPlayed, "Last played date");

        stats.TotalHoursPlayed = newHours;
        stats.HighScore = newScore;
        stats.LastPlayedDate = newDate;

        _statistics.Update(stats);
        _statistics.Save();
        _logger.Info($"Statistics updated: Player={playerId}, Game={gameId}, Hours={newHours:F1}, HighScore={newScore}.");
        return stats;
    }

    /// <summary>Adds extra playing hours to an existing record.</summary>
    public PlayerStatistics AddHours(int playerId, int gameId, double additionalHours)
    {
        EnsurePlayerAndGameExist(playerId, gameId);
        PlayerStatistics stats = GetExistingStatistics(playerId, gameId);

        double hours = Validator.ValidateHours(additionalHours, mustBePositive: true);
        stats.AddHours(hours);

        _statistics.Update(stats);
        _statistics.Save();
        _logger.Info($"Hours added: Player={playerId}, Game={gameId}, Added={hours:F1}, Total={stats.TotalHoursPlayed:F1}.");
        return stats;
    }

    /// <summary>Stores a new high score only if it beats the current one. Returns true when updated.</summary>
    public bool UpdateHighScore(int playerId, int gameId, int newScore)
    {
        EnsurePlayerAndGameExist(playerId, gameId);
        PlayerStatistics stats = GetExistingStatistics(playerId, gameId);

        int score = Validator.ValidateScore(newScore);
        bool improved = stats.TryUpdateHighScore(score);

        if (improved)
        {
            _statistics.Update(stats);
            _statistics.Save();
            _logger.Info($"High score updated: Player={playerId}, Game={gameId}, NewHighScore={score}.");
        }

        return improved;
    }

    /// <summary>Linear search for the record that links one player to one game.</summary>
    public PlayerStatistics? FindStatistics(int playerId, int gameId)
    {
        IReadOnlyList<PlayerStatistics> all = _statistics.GetAll();
        int index = SearchAlgorithms.LinearSearch(all, s => s.PlayerId == playerId && s.GameId == gameId);
        return index >= 0 ? all[index] : null;
    }

    public IReadOnlyList<PlayerStatistics> GetAllStatistics() => _statistics.GetAll();

    public IReadOnlyList<PlayerStatistics> GetForPlayer(int playerId) =>
        SearchAlgorithms.LinearSearchAll(_statistics.GetAll(), s => s.PlayerId == playerId);

    public IReadOnlyList<PlayerStatistics> GetForGame(int gameId) =>
        SearchAlgorithms.LinearSearchAll(_statistics.GetAll(), s => s.GameId == gameId);

    /// <summary>Builds one aggregate row per active player (total hours, best score, games played).</summary>
    public List<PlayerSummary> GetPlayerSummaries()
    {
        var summaries = new List<PlayerSummary>();
        IReadOnlyList<PlayerStatistics> allStats = _statistics.GetAll();

        foreach (Player player in _players.GetAll().Where(p => !p.IsArchived))
        {
            List<PlayerStatistics> mine = allStats.Where(s => s.PlayerId == player.Id).ToList();

            summaries.Add(new PlayerSummary
            {
                PlayerId = player.Id,
                Username = player.Username,
                FullName = player.FullName,
                TotalHours = mine.Sum(s => s.TotalHoursPlayed),
                HighestScore = mine.Count == 0 ? 0 : mine.Max(s => s.HighScore),
                GamesPlayed = mine.Count
            });
        }

        return summaries;
    }

    private PlayerStatistics GetExistingStatistics(int playerId, int gameId) =>
        FindStatistics(playerId, gameId)
        ?? throw new EntityNotFoundException(
            $"No statistics are recorded for player {playerId} and game {gameId}.");

    private void EnsurePlayerAndGameExist(int playerId, int gameId)
    {
        Player? player = _players.GetById(playerId);
        if (player == null || player.IsArchived)
        {
            throw new EntityNotFoundException($"Player with ID {playerId} was not found.");
        }

        Game? game = _games.GetById(gameId);
        if (game == null || game.IsArchived)
        {
            throw new EntityNotFoundException($"Game with ID {gameId} was not found.");
        }
    }
}
