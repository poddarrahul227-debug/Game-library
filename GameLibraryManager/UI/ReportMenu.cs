using GameLibraryManager.Interfaces;
using GameLibraryManager.Reports;
using GameLibraryManager.Services;

namespace GameLibraryManager.UI;

/// <summary>Console menu for reports and leaderboards.</summary>
public class ReportMenu : MenuBase
{
    private readonly PlayerService _players;
    private readonly GameService _games;
    private readonly SortingService _sorting;
    private readonly ReportGenerator _reports;
    private readonly string _exportDirectory;

    public ReportMenu(
        PlayerService players,
        GameService games,
        SortingService sorting,
        ReportGenerator reports,
        string exportDirectory,
        IActivityLogger logger) : base(logger)
    {
        _players = players;
        _games = games;
        _sorting = sorting;
        _reports = reports;
        _exportDirectory = exportDirectory;
    }

    public override string Title => "REPORTS & LEADERBOARDS";

    protected override IReadOnlyList<MenuItem> CreateItems() => new List<MenuItem>
    {
        new("Totals (registered players and games)", () => Console.WriteLine(_reports.TotalsReport())),
        new("Most active players", () => Console.WriteLine(_reports.MostActivePlayersReport())),
        new("Highest scoring players", () => Console.WriteLine(_reports.HighestScoringPlayersReport())),
        new("Individual player statistics", PlayerReport),
        new("Game-wise statistics", GameReport),
        new("Export leaderboard to CSV", ExportCsv),
        new("Sorting performance comparison (manual vs built-in)", Benchmark)
    };

    private void PlayerReport()
    {
        Console.WriteLine(_reports.FormatPlayerTable(_players.GetActivePlayers()));
        int id = ConsoleHelper.ReadInt("Player ID: ", 1);
        Console.WriteLine(_reports.PlayerReport(id));
    }

    private void GameReport()
    {
        Console.WriteLine(_reports.FormatGameTable(_games.GetActiveGames()));
        int id = ConsoleHelper.ReadInt("Game ID: ", 1);
        Console.WriteLine(_reports.GameReport(id));
    }

    private void ExportCsv()
    {
        string path = _reports.ExportLeaderboardCsv(_exportDirectory);
        ConsoleHelper.ShowSuccess($"Leaderboard exported to: {path}");
    }

    private void Benchmark()
    {
        Console.WriteLine("Sorting players by total hours:");
        Console.WriteLine(_sorting.RunBenchmark());
    }
}
