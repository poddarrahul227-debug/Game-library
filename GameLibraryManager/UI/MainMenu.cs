using GameLibraryManager.Interfaces;

namespace GameLibraryManager.UI;

/// <summary>Top-level menu that opens the sub-menus.</summary>
public class MainMenu : MenuBase
{
    private readonly IReadOnlyList<IMenu> _subMenus;

    public MainMenu(IReadOnlyList<IMenu> subMenus, IActivityLogger logger) : base(logger)
    {
        _subMenus = subMenus;
    }

    public override string Title => "GAME LIBRARY & PLAYER STATISTICS MANAGER";

    protected override string ExitLabel => "Exit application";

    protected override bool PauseAfterAction => false;

    protected override IReadOnlyList<MenuItem> CreateItems()
    {
        var items = new List<MenuItem>();
        foreach (IMenu menu in _subMenus)
        {
            IMenu captured = menu;
            items.Add(new MenuItem(captured.Title, captured.Run));
        }

        return items;
    }
}
