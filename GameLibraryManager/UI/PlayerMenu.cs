using GameLibraryManager.Interfaces;
using GameLibraryManager.Models;
using GameLibraryManager.Reports;
using GameLibraryManager.Services;

namespace GameLibraryManager.UI;

/// <summary>Console menu for player management.</summary>
public class PlayerMenu : MenuBase
{
    private readonly PlayerService _players;
    private readonly SortingService _sorting;
    private readonly ReportGenerator _reports;

    public PlayerMenu(PlayerService players, SortingService sorting, ReportGenerator reports, IActivityLogger logger)
        : base(logger)
    {
        _players = players;
        _sorting = sorting;
        _reports = reports;
    }

    public override string Title => "PLAYER MANAGEMENT";

    protected override IReadOnlyList<MenuItem> CreateItems() => new List<MenuItem>
    {
        new("Register new player", RegisterPlayer),
        new("View all players", ViewPlayers),
        new("Search players", SearchPlayers),
        new("Update player information", UpdatePlayer),
        new("Archive player", ArchivePlayer),
        new("Delete player permanently", DeletePlayer),
        new("Sort players by total gaming hours", SortByHours),
        new("Sort players by highest score", SortByScore)
    };

    private void RegisterPlayer()
    {
        ConsoleHelper.ShowInfo("--- Register New Player ---");
        string username = ConsoleHelper.ReadRequired("Username (3-20 letters, digits or _): ");
        string fullName = ConsoleHelper.ReadRequired("Full name: ");
        string email = ConsoleHelper.ReadRequired("Email address: ");

        Player player = _players.Register(username, fullName, email);
        ConsoleHelper.ShowSuccess($"Player registered successfully with ID {player.Id}.");
    }

    private void ViewPlayers()
    {
        Console.WriteLine(_reports.FormatPlayerTable(_players.GetActivePlayers()));
    }

    private void SearchPlayers()
    {
        Console.WriteLine("Search by:  1. Player ID (binary search)   2. Username (linear search)");
        int option = ConsoleHelper.ReadInt("Select search type: ", 1, 2);

        if (option == 1)
        {
            int id = ConsoleHelper.ReadInt("Player ID: ", 1);
            Player? player = _players.FindById(id);
            Console.WriteLine(_reports.FormatPlayerTable(player == null ? Array.Empty<Player>() : new[] { player }));
        }
        else
        {
            string term = ConsoleHelper.ReadRequired("Username (full or partial): ");
            Console.WriteLine(_reports.FormatPlayerTable(_players.SearchByUsername(term)));
        }
    }

    private void UpdatePlayer()
    {
        Console.WriteLine(_reports.FormatPlayerTable(_players.GetActivePlayers()));
        int id = ConsoleHelper.ReadInt("ID of the player to update: ", 1);
        Player current = _players.GetExisting(id);

        ConsoleHelper.ShowInfo($"Updating: {current.GetSummary()}  (press Enter to keep the current value)");
        string username = ConsoleHelper.ReadOptional($"New username [{current.Username}]: ");
        string fullName = ConsoleHelper.ReadOptional($"New full name [{current.FullName}]: ");
        string email = ConsoleHelper.ReadOptional($"New email [{current.Email}]: ");

        _players.UpdatePlayer(id, username, fullName, email);
        ConsoleHelper.ShowSuccess("Player updated successfully.");
    }

    private void ArchivePlayer()
    {
        Console.WriteLine(_reports.FormatPlayerTable(_players.GetActivePlayers()));
        int id = ConsoleHelper.ReadInt("ID of the player to archive: ", 1);
        Player player = _players.GetExisting(id);

        if (ConsoleHelper.Confirm($"Archive '{player.Username}'?"))
        {
            _players.ArchivePlayer(id);
            ConsoleHelper.ShowSuccess("Player archived.");
        }
        else
        {
            ConsoleHelper.ShowInfo("Cancelled.");
        }
    }

    private void DeletePlayer()
    {
        Console.WriteLine(_reports.FormatPlayerTable(_players.GetActivePlayers()));
        int id = ConsoleHelper.ReadInt("ID of the player to delete permanently: ", 1);

        if (ConsoleHelper.Confirm("This cannot be undone. Delete this player?"))
        {
            _players.DeletePlayer(id);
            ConsoleHelper.ShowSuccess("Player deleted.");
        }
        else
        {
            ConsoleHelper.ShowInfo("Cancelled.");
        }
    }

    private void SortByHours()
    {
        Console.WriteLine(_reports.FormatPlayerSummaryTable(
            _sorting.SortPlayersByHours(), "PLAYERS SORTED BY TOTAL GAMING HOURS"));
    }

    private void SortByScore()
    {
        Console.WriteLine(_reports.FormatPlayerSummaryTable(
            _sorting.SortPlayersByHighScore(), "PLAYERS SORTED BY HIGHEST SCORE"));
    }
}
