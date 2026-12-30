using GameLibraryManager.Models;
using GameLibraryManager.Reports;
using GameLibraryManager.Services;
using GameLibraryManager.Utilities;
using GameLibraryManager.Interfaces;

namespace GameLibraryManager.UI;

/// <summary>Console menu for game management.</summary>
public class GameMenu : MenuBase
{
    private readonly GameService _games;
    private readonly SortingService _sorting;
    private readonly ReportGenerator _reports;

    public GameMenu(GameService games, SortingService sorting, ReportGenerator reports, IActivityLogger logger)
        : base(logger)
    {
        _games = games;
        _sorting = sorting;
        _reports = reports;
    }

    public override string Title => "GAME MANAGEMENT";

    protected override IReadOnlyList<MenuItem> CreateItems() => new List<MenuItem>
    {
        new("Add new game", AddGame),
        new("View all games", ViewGames),
        new("Search games", SearchGames),
        new("Update game details", UpdateGame),
        new("Archive game", ArchiveGame),
        new("Delete game permanently", DeleteGame),
        new("Sort games by name (manual insertion sort)", SortGames)
    };

    private void AddGame()
    {
        ConsoleHelper.ShowInfo("--- Add New Game ---");
        string name = ConsoleHelper.ReadRequired("Game name: ");
        string genre = ConsoleHelper.ReadRequired("Genre: ");
        int year = ConsoleHelper.ReadInt("Release year: ", Validator.MinReleaseYear, Validator.MaxReleaseYear);
        string description = ConsoleHelper.ReadOptional("Description (optional): ");

        Game game = _games.AddGame(name, genre, year, description);
        ConsoleHelper.ShowSuccess($"Game added successfully with ID {game.Id}.");
    }

    private void ViewGames()
    {
        Console.WriteLine(_reports.FormatGameTable(_games.GetActiveGames()));
    }

    private void SearchGames()
    {
        Console.WriteLine("Search by:  1. Game ID (binary search)   2. Game name (linear search)");
        int option = ConsoleHelper.ReadInt("Select search type: ", 1, 2);

        if (option == 1)
        {
            int id = ConsoleHelper.ReadInt("Game ID: ", 1);
            Game? game = _games.FindById(id);
            Console.WriteLine(_reports.FormatGameTable(game == null ? Array.Empty<Game>() : new[] { game }));
        }
        else
        {
            string term = ConsoleHelper.ReadRequired("Game name (full or partial): ");
            Console.WriteLine(_reports.FormatGameTable(_games.SearchByName(term)));
        }
    }

    private void UpdateGame()
    {
        Console.WriteLine(_reports.FormatGameTable(_games.GetActiveGames()));
        int id = ConsoleHelper.ReadInt("ID of the game to update: ", 1);
        Game current = _games.GetExisting(id);

        ConsoleHelper.ShowInfo($"Updating: {current.GetSummary()}  (press Enter to keep the current value)");
        string name = ConsoleHelper.ReadOptional($"New name [{current.Name}]: ");
        string genre = ConsoleHelper.ReadOptional($"New genre [{current.Genre}]: ");
        int? year = ConsoleHelper.ReadOptionalInt(
            $"New release year [{current.ReleaseYear}]: ", Validator.MinReleaseYear, Validator.MaxReleaseYear);
        string description = ConsoleHelper.ReadOptional("New description: ");

        _games.UpdateGame(id, name, genre, year, description);
        ConsoleHelper.ShowSuccess("Game updated successfully.");
    }

    private void ArchiveGame()
    {
        Console.WriteLine(_reports.FormatGameTable(_games.GetActiveGames()));
        int id = ConsoleHelper.ReadInt("ID of the game to archive: ", 1);
        Game game = _games.GetExisting(id);

        if (ConsoleHelper.Confirm($"Archive '{game.Name}'?"))
        {
            _games.ArchiveGame(id);
            ConsoleHelper.ShowSuccess("Game archived.");
        }
        else
        {
            ConsoleHelper.ShowInfo("Cancelled.");
        }
    }

    private void DeleteGame()
    {
        Console.WriteLine(_reports.FormatGameTable(_games.GetActiveGames()));
        int id = ConsoleHelper.ReadInt("ID of the game to delete permanently: ", 1);

        if (ConsoleHelper.Confirm("This cannot be undone. Delete this game?"))
        {
            _games.DeleteGame(id);
            ConsoleHelper.ShowSuccess("Game deleted.");
        }
        else
        {
            ConsoleHelper.ShowInfo("Cancelled.");
        }
    }

    private void SortGames()
    {
        Console.WriteLine(_reports.FormatGameTable(_sorting.SortGamesByName()));
    }
}
