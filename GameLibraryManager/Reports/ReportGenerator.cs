using System.Globalization;
using System.Text;
using GameLibraryManager.Exceptions;
using GameLibraryManager.Interfaces;
using GameLibraryManager.Models;
using GameLibraryManager.Services;

namespace GameLibraryManager.Reports;

/// <summary>Builds clean, readable console reports and exports the leaderboard to CSV.</summary>
public class ReportGenerator
{
    private const int LineWidth = 86;

    private readonly PlayerService _players;
    private readonly GameService _games;
    private readonly StatisticsService _statistics;
    private readonly SortingService _sorting;
    private readonly IActivityLogger _logger;

    public ReportGenerator(
        PlayerService players,
        GameService games,
        StatisticsService statistics,
        SortingService sorting,
        IActivityLogger logger)
    {
        _players = players;
        _games = games;
        _statistics = statistics;
        _sorting = sorting;
        _logger = logger;
    }

    // ------------------------------------------------------------------
    // Reports and leaderboards
    // ------------------------------------------------------------------

    public string TotalsReport()
    {
        var sb = new StringBuilder();
        sb.AppendLine(Banner("SYSTEM TOTALS"));
        sb.AppendLine($"Total registered players  : {_players.GetActivePlayers().Count}");
        sb.AppendLine($"Total registered games    : {_games.GetActiveGames().Count}");
        sb.AppendLine($"Statistics records        : {_statistics.GetAllStatistics().Count}");
        sb.AppendLine($"Archived players / games  : {_players.CountArchived()} / {_games.CountArchived()}");
        return sb.ToString();
    }

    public string MostActivePlayersReport(int top = 10) =>
        FormatPlayerSummaryTable(_sorting.SortPlayersByHours(), "MOST ACTIVE PLAYERS (by total hours)", top);

    public string HighestScoringPlayersReport(int top = 10) =>
        FormatPlayerSummaryTable(_sorting.SortPlayersByHighScore(), "HIGHEST SCORING PLAYERS", top);

    public string PlayerReport(int playerId)
    {
        Player player = _players.GetExisting(playerId);
        IReadOnlyList<PlayerStatistics> stats = _statistics.GetForPlayer(playerId);

        var sb = new StringBuilder();
        sb.AppendLine(Banner($"PLAYER STATISTICS - {player.Username}"));
        sb.AppendLine($"Player ID    : {player.Id}");
        sb.AppendLine($"Full name    : {player.FullName}");
        sb.AppendLine($"Email        : {player.Email}");
        sb.AppendLine($"Registered   : {player.RegistrationDate:yyyy-MM-dd}");
        sb.AppendLine(new string('-', LineWidth));

        if (stats.Count == 0)
        {
            sb.AppendLine("No statistics have been recorded for this player yet.");
            return sb.ToString();
        }

        sb.Append(FormatStatisticsTable(stats));
        sb.AppendLine(new string('-', LineWidth));
        sb.AppendLine($"Games played : {stats.Count}");
        sb.AppendLine($"Total hours  : {Number(stats.Sum(s => s.TotalHoursPlayed), 1)}");
        sb.AppendLine($"Best score   : {stats.Max(s => s.HighScore)}");
        return sb.ToString();
    }

    public string GameReport(int gameId)
    {
        Game game = _games.GetExisting(gameId);
        IReadOnlyList<PlayerStatistics> stats = _statistics.GetForGame(gameId);

        var sb = new StringBuilder();
        sb.AppendLine(Banner($"GAME STATISTICS - {game.Name}"));
        sb.AppendLine($"Game ID      : {game.Id}");
        sb.AppendLine($"Genre        : {game.Genre}");
        sb.AppendLine($"Release year : {game.ReleaseYear}");
        sb.AppendLine(new string('-', LineWidth));

        if (stats.Count == 0)
        {
            sb.AppendLine("No player has recorded statistics for this game yet.");
            return sb.ToString();
        }

        PlayerStatistics best = stats[0];
        foreach (PlayerStatistics s in stats)
        {
            if (s.HighScore > best.HighScore)
            {
                best = s;
            }
        }

        double totalHours = stats.Sum(s => s.TotalHoursPlayed);
        string bestName = _players.FindById(best.PlayerId, true)?.Username ?? $"#{best.PlayerId}";

        sb.Append(FormatStatisticsTable(stats));
        sb.AppendLine(new string('-', LineWidth));
        sb.AppendLine($"Players        : {stats.Count}");
        sb.AppendLine($"Total hours    : {Number(totalHours, 1)}");
        sb.AppendLine($"Average hours  : {Number(totalHours / stats.Count, 1)}");
        sb.AppendLine($"Top score      : {best.HighScore} ({bestName})");
        return sb.ToString();
    }

    /// <summary>Exports the "most active players" leaderboard to a timestamped CSV file.</summary>
    public string ExportLeaderboardCsv(string directory)
    {
        List<PlayerSummary> ranked = _sorting.SortPlayersByHours();

        var sb = new StringBuilder();
        sb.AppendLine("Rank,Username,FullName,TotalHours,HighestScore,GamesPlayed");
        for (int i = 0; i < ranked.Count; i++)
        {
            PlayerSummary p = ranked[i];
            sb.AppendLine(string.Join(",",
                (i + 1).ToString(CultureInfo.InvariantCulture),
                Csv(p.Username),
                Csv(p.FullName),
                p.TotalHours.ToString("F1", CultureInfo.InvariantCulture),
                p.HighestScore.ToString(CultureInfo.InvariantCulture),
                p.GamesPlayed.ToString(CultureInfo.InvariantCulture)));
        }

        try
        {
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, $"leaderboard_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
            File.WriteAllText(path, sb.ToString());
            _logger.Info($"Report exported: {path}");
            return path;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger.Error("Could not export the CSV report", ex);
            throw new DataPersistenceException($"Could not export the report: {ex.Message}", ex);
        }
    }

    // ------------------------------------------------------------------
    // Table formatting helpers (used by reports and menus)
    // ------------------------------------------------------------------

    public string FormatPlayerTable(IEnumerable<Player> players)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"{Fit("ID", 6)}{Fit("Username", 18)}{Fit("Full Name", 22)}{Fit("Email", 28)}{Fit("Registered", 12)}");
        sb.AppendLine(new string('-', LineWidth));

        int count = 0;
        foreach (Player p in players)
        {
            sb.AppendLine($"{Fit(p.Id.ToString(CultureInfo.InvariantCulture), 6)}{Fit(p.Username, 18)}{Fit(p.FullName, 22)}{Fit(p.Email, 28)}{Fit(p.RegistrationDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), 12)}");
            count++;
        }

        if (count == 0)
        {
            sb.AppendLine("(no players found)");
        }

        return sb.ToString();
    }

    public string FormatGameTable(IEnumerable<Game> games)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"{Fit("ID", 6)}{Fit("Name", 28)}{Fit("Genre", 16)}{Fit("Year", 6)}{Fit("Description", 30)}");
        sb.AppendLine(new string('-', LineWidth));

        int count = 0;
        foreach (Game g in games)
        {
            sb.AppendLine($"{Fit(g.Id.ToString(CultureInfo.InvariantCulture), 6)}{Fit(g.Name, 28)}{Fit(g.Genre, 16)}{Fit(g.ReleaseYear.ToString(CultureInfo.InvariantCulture), 6)}{Fit(g.Description, 30)}");
            count++;
        }

        if (count == 0)
        {
            sb.AppendLine("(no games found)");
        }

        return sb.ToString();
    }

    public string FormatPlayerSummaryTable(IEnumerable<PlayerSummary> summaries, string title, int? top = null)
    {
        List<PlayerSummary> rows = top.HasValue ? summaries.Take(top.Value).ToList() : summaries.ToList();

        var sb = new StringBuilder();
        sb.AppendLine(Banner(title));
        sb.AppendLine($"{Fit("Rank", 6)}{Fit("Username", 18)}{Fit("Full Name", 24)}{Fit("Hours", 12)}{Fit("High Score", 14)}{Fit("Games", 8)}");
        sb.AppendLine(new string('-', LineWidth));

        for (int i = 0; i < rows.Count; i++)
        {
            PlayerSummary p = rows[i];
            sb.AppendLine($"{Fit((i + 1).ToString(CultureInfo.InvariantCulture), 6)}{Fit(p.Username, 18)}{Fit(p.FullName, 24)}{Fit(Number(p.TotalHours, 1), 12)}{Fit(p.HighestScore.ToString(CultureInfo.InvariantCulture), 14)}{Fit(p.GamesPlayed.ToString(CultureInfo.InvariantCulture), 8)}");
        }

        if (rows.Count == 0)
        {
            sb.AppendLine("(no players found)");
        }

        return sb.ToString();
    }

    public string FormatStatisticsTable(IEnumerable<PlayerStatistics> statistics)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"{Fit("Player", 20)}{Fit("Game", 26)}{Fit("Hours", 10)}{Fit("High Score", 12)}{Fit("Last Played", 14)}");
        sb.AppendLine(new string('-', LineWidth));

        int count = 0;
        foreach (PlayerStatistics s in statistics)
        {
            string player = _players.FindById(s.PlayerId, true)?.Username ?? $"#{s.PlayerId}";
            string game = _games.FindById(s.GameId, true)?.Name ?? $"#{s.GameId}";

            sb.AppendLine($"{Fit(player, 20)}{Fit(game, 26)}{Fit(Number(s.TotalHoursPlayed, 1), 10)}{Fit(s.HighScore.ToString(CultureInfo.InvariantCulture), 12)}{Fit(s.LastPlayedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), 14)}");
            count++;
        }

        if (count == 0)
        {
            sb.AppendLine("(no statistics found)");
        }

        return sb.ToString();
    }

    // ------------------------------------------------------------------
    // Private helpers
    // ------------------------------------------------------------------

    private static string Banner(string title)
    {
        string line = new('=', LineWidth);
        return $"{line}{Environment.NewLine} {title}{Environment.NewLine}{line}";
    }

    private static string Fit(string? text, int width)
    {
        text ??= string.Empty;
        if (text.Length > width - 1)
        {
            text = text.Substring(0, Math.Max(0, width - 3)) + "..";
        }

        return text.PadRight(width);
    }

    private static string Number(double value, int decimals) =>
        value.ToString("F" + decimals, CultureInfo.InvariantCulture);

    private static string Csv(string value)
    {
        if (value.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0)
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        return value;
    }
}
