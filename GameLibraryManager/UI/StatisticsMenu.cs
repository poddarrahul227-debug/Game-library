using GameLibraryManager.Interfaces;
using GameLibraryManager.Reports;
using GameLibraryManager.Services;

namespace GameLibraryManager.UI;

/// <summary>Console menu for player statistics.</summary>
public class StatisticsMenu : MenuBase
{
    private readonly PlayerService _players;
    private readonly GameService _games;
    private readonly StatisticsService _statistics;
    private readonly ReportGenerator _reports;

    public StatisticsMenu(
        PlayerService players,
        GameService games,
        StatisticsService statistics,
        ReportGenerator reports,
        IActivityLogger logger) : base(logger)
    {
        _players = players;
        _games = games;
        _statistics = statistics;
        _reports = reports;
    }

    public override string Title => "PLAYER STATISTICS";

    protected override IReadOnlyList<MenuItem> CreateItems() => new List<MenuItem>
    {
        new("Record gameplay statistics", RecordStatistics),
        new("Update existing statistics", UpdateStatistics),
        new("Add additional playing hours", AddHours),
        new("Update high score", UpdateHighScore),
        new("View individual player statistics", ViewPlayerStatistics),
        new("View game-specific statistics", ViewGameStatistics)
    };

    private void RecordStatistics()
    {
        (int playerId, int gameId) = AskForPlayerAndGame();
        double hours = ConsoleHelper.ReadDouble("Total hours played: ", 0);
        int score = ConsoleHelper.ReadInt("High score: ", 0);
        DateTime lastPlayed = ConsoleHelper.ReadDate("Last played date (yyyy-MM-dd, Enter = today): ");

        _statistics.RecordStatistics(playerId, gameId, hours, score, lastPlayed);
        ConsoleHelper.ShowSuccess("Statistics recorded successfully.");
    }

    private void UpdateStatistics()
    {
        (int playerId, int gameId) = AskForPlayerAndGame();
        double hours = ConsoleHelper.ReadDouble("New total hours played: ", 0);
        int score = ConsoleHelper.ReadInt("New high score: ", 0);
        DateTime lastPlayed = ConsoleHelper.ReadDate("Last played date (yyyy-MM-dd, Enter = today): ");

        _statistics.UpdateStatistics(playerId, gameId, hours, score, lastPlayed);
        ConsoleHelper.ShowSuccess("Statistics updated successfully.");
    }

    private void AddHours()
    {
        (int playerId, int gameId) = AskForPlayerAndGame();
        double extra = ConsoleHelper.ReadDouble("Additional hours played: ", 0);

        var stats = _statistics.AddHours(playerId, gameId, extra);
        ConsoleHelper.ShowSuccess($"Hours added. New total: {stats.TotalHoursPlayed:F1} hours.");
    }

    private void UpdateHighScore()
    {
        (int playerId, int gameId) = AskForPlayerAndGame();
        int score = ConsoleHelper.ReadInt("New score: ", 0);

        if (_statistics.UpdateHighScore(playerId, gameId, score))
        {
            ConsoleHelper.ShowSuccess("New high score saved!");
        }
        else
        {
            ConsoleHelper.ShowInfo("That score does not beat the current high score, so nothing was changed.");
        }
    }

    private void ViewPlayerStatistics()
    {
        int playerId = AskForPlayer();
        Console.WriteLine(_reports.PlayerReport(playerId));
    }

    private void ViewGameStatistics()
    {
        Console.WriteLine(_reports.FormatGameTable(_games.GetActiveGames()));
        int gameId = ConsoleHelper.ReadInt("Game ID: ", 1);
        Console.WriteLine(_reports.GameReport(gameId));
    }

    private int AskForPlayer()
    {
        Console.WriteLine(_reports.FormatPlayerTable(_players.GetActivePlayers()));
        return ConsoleHelper.ReadInt("Player ID: ", 1);
    }

    private (int PlayerId, int GameId) AskForPlayerAndGame()
    {
        int playerId = AskForPlayer();
        Console.WriteLine(_reports.FormatGameTable(_games.GetActiveGames()));
        int gameId = ConsoleHelper.ReadInt("Game ID: ", 1);
        return (playerId, gameId);
    }
}
