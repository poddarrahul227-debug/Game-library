using GameLibraryManager.Logging;
using GameLibraryManager.Models;
using GameLibraryManager.Repositories;
using GameLibraryManager.Services;
using GameLibraryManager.Strategies;

namespace GameLibraryManager.Tests;

/// <summary>Builds a fresh, fully wired set of services backed by in-memory repositories.</summary>
public class ServiceFixture
{
    public InMemoryRepository<Player> PlayerRepository { get; } = new();
    public InMemoryRepository<Game> GameRepository { get; } = new();
    public InMemoryRepository<PlayerStatistics> StatisticsRepository { get; } = new();
    public EntityFactory Factory { get; } = new();

    public PlayerService Players { get; }
    public GameService Games { get; }
    public StatisticsService Statistics { get; }
    public SortingService Sorting { get; }

    public ServiceFixture()
    {
        var logger = new NullLogger();

        Players = new PlayerService(PlayerRepository, StatisticsRepository, Factory, logger);
        Games = new GameService(GameRepository, StatisticsRepository, Factory, logger);
        Statistics = new StatisticsService(StatisticsRepository, PlayerRepository, GameRepository, Factory, logger);
        Sorting = new SortingService(
            Statistics,
            Games,
            new PlayerHoursSortStrategy(),
            new PlayerHighScoreSortStrategy(),
            new GameNameSortStrategy());
    }

    /// <summary>Registers a valid sample player quickly.</summary>
    public Player AddPlayer(string username) =>
        Players.Register(username, $"{username} Tester", $"{username}@example.com");

    public Game AddGame(string name) =>
        Games.AddGame(name, "Action", 2020, "Sample game");
}
