using GameLibraryManager.Interfaces;
using GameLibraryManager.Models;
using GameLibraryManager.Utilities;

namespace GameLibraryManager.Services;

/// <summary>Applies the injected sort strategies to real system data.</summary>
public class SortingService
{
    private readonly StatisticsService _statistics;
    private readonly GameService _games;
    private readonly ISortStrategy<PlayerSummary> _hoursStrategy;
    private readonly ISortStrategy<PlayerSummary> _scoreStrategy;
    private readonly ISortStrategy<Game> _gameNameStrategy;

    public SortingService(
        StatisticsService statistics,
        GameService games,
        ISortStrategy<PlayerSummary> hoursStrategy,
        ISortStrategy<PlayerSummary> scoreStrategy,
        ISortStrategy<Game> gameNameStrategy)
    {
        _statistics = statistics;
        _games = games;
        _hoursStrategy = hoursStrategy;
        _scoreStrategy = scoreStrategy;
        _gameNameStrategy = gameNameStrategy;
    }

    public List<PlayerSummary> SortPlayersByHours() =>
        _hoursStrategy.Sort(_statistics.GetPlayerSummaries());

    public List<PlayerSummary> SortPlayersByHighScore() =>
        _scoreStrategy.Sort(_statistics.GetPlayerSummaries());

    public List<Game> SortGamesByName() =>
        _gameNameStrategy.Sort(_games.GetActiveGames());

    /// <summary>Times the manual sorts against the built-in sort using the current player data.</summary>
    public string RunBenchmark()
    {
        List<PlayerSummary> data = _statistics.GetPlayerSummaries();
        return SortBenchmark.Compare(data, _hoursStrategy.Compare);
    }
}
