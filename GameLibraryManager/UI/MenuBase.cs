using GameLibraryManager.Exceptions;
using GameLibraryManager.Interfaces;

namespace GameLibraryManager.UI;

/// <summary>
/// Template for every console menu (polymorphism): subclasses provide the title and the
/// items, while this class handles the display loop and the error handling.
/// </summary>
public abstract class MenuBase : IMenu
{
    private readonly IActivityLogger _logger;

    protected MenuBase(IActivityLogger logger)
    {
        _logger = logger;
    }

    public abstract string Title { get; }

    protected virtual string ExitLabel => "Back";

    /// <summary>Menus that only open other menus do not need a "press Enter" pause.</summary>
    protected virtual bool PauseAfterAction => true;

    protected abstract IReadOnlyList<MenuItem> CreateItems();

    public void Run()
    {
        IReadOnlyList<MenuItem> items = CreateItems();

        while (true)
        {
            ConsoleHelper.PrintHeader(Title);
            for (int i = 0; i < items.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {items[i].Label}");
            }

            Console.WriteLine($"  0. {ExitLabel}");
            Console.WriteLine();

            int choice = ConsoleHelper.ReadInt("Select an option: ", 0, items.Count);
            if (choice == 0)
            {
                return;
            }

            Execute(items[choice - 1]);
        }
    }

    private void Execute(MenuItem item)
    {
        try
        {
            Console.WriteLine();
            item.Action();
        }
        catch (AppException ex)
        {
            // Expected problems: validation, duplicates, missing records, file errors.
            ConsoleHelper.ShowError(ex.Message);
        }
        catch (Exception ex) when (ex is not EndOfStreamException)
        {
            _logger.Error($"Unexpected error in menu action '{item.Label}'", ex);
            ConsoleHelper.ShowError("An unexpected error occurred. Details were written to the log file.");
        }

        if (PauseAfterAction)
        {
            ConsoleHelper.Pause();
        }
    }
}
