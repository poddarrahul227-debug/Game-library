using GameLibraryManager.Exceptions;
using GameLibraryManager.Interfaces;
using GameLibraryManager.Logging;
using GameLibraryManager.Models;
using GameLibraryManager.Reports;
using GameLibraryManager.Repositories;
using GameLibraryManager.Services;
using GameLibraryManager.Strategies;
using GameLibraryManager.UI;

namespace GameLibraryManager;

/// <summary>
/// Composition root: creates every object, wires the dependencies together and runs the main menu.
/// Keeps Program.cs minimal.
/// </summary>
public class ApplicationHost
{
    public int Run()
    {
        string dataDirectory = Path.Combine(AppContext.BaseDirectory, "Data");
        IActivityLogger logger = new FileLogger(Path.Combine(dataDirectory, "activity_log.txt"));

        logger.Info("Application started.");

        try
        {
            // Repositories (JSON persistence)
            var games = new JsonRepository<Game>(Path.Combine(dataDirectory, "games.json"), logger);
            var players = new JsonRepository<Player>(Path.Combine(dataDirectory, "players.json"), logger);
            var statistics = new JsonRepository<PlayerStatistics>(Path.Combine(dataDirectory, "statistics.json"), logger);

            games.Load();
            players.Load();
            statistics.Load();
            WarnIfRecovered(games, players, statistics);

            // Services
            IEntityFactory factory = new EntityFactory();
            var gameService = new GameService(games, statistics, factory, logger);
            var playerService = new PlayerService(players, statistics, factory, logger);
            var statisticsService = new StatisticsService(statistics, players, games, factory, logger);

            var sortingService = new SortingService(
                statisticsService,
                gameService,
                new PlayerHoursSortStrategy(),
                new PlayerHighScoreSortStrategy(),
                new GameNameSortStrategy());

            var reports = new ReportGenerator(playerService, gameService, statisticsService, sortingService, logger);

            // Menus
            string exportDirectory = Path.Combine(dataDirectory, "Reports");
            var subMenus = new List<IMenu>
            {
                new GameMenu(gameService, sortingService, reports, logger),
                new PlayerMenu(playerService, sortingService, reports, logger),
                new StatisticsMenu(playerService, gameService, statisticsService, reports, logger),
                new ReportMenu(playerService, gameService, sortingService, reports, exportDirectory, logger)
            };

            new MainMenu(subMenus, logger).Run();

            Console.WriteLine("Goodbye! All data has been saved.");
            return 0;
        }
        catch (DataPersistenceException ex)
        {
            logger.Error("Fatal data error", ex);
            ConsoleHelper.ShowError($"{ex.Message}{Environment.NewLine}The application cannot continue. Check the data folder permissions.");
            return 1;
        }
        catch (EndOfStreamException)
        {
            logger.Info("Console input was closed. Shutting down.");
            return 0;
        }
        catch (Exception ex)
        {
            logger.Error("Unhandled exception", ex);
            ConsoleHelper.ShowError("A fatal error occurred. Details were written to the log file.");
            return 1;
        }
        finally
        {
            logger.Info("Application shut down.");
        }
    }

    private static void WarnIfRecovered(
        JsonRepository<Game> games,
        JsonRepository<Player> players,
        JsonRepository<PlayerStatistics> statistics)
    {
        if (games.RecoveredFromCorruption)
        {
            ConsoleHelper.ShowError($"{Path.GetFileName(games.FilePath)} was corrupted. A backup was saved and an empty file created.");
        }

        if (players.RecoveredFromCorruption)
        {
            ConsoleHelper.ShowError($"{Path.GetFileName(players.FilePath)} was corrupted. A backup was saved and an empty file created.");
        }

        if (statistics.RecoveredFromCorruption)
        {
            ConsoleHelper.ShowError($"{Path.GetFileName(statistics.FilePath)} was corrupted. A backup was saved and an empty file created.");
        }
    }
}
