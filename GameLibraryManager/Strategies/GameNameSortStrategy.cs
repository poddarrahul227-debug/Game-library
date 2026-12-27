using GameLibraryManager.Models;

namespace GameLibraryManager.Strategies;

/// <summary>Orders games alphabetically by name (case-insensitive).</summary>
public class GameNameSortStrategy : ManualSortStrategy<Game>
{
    public override string Name => "Game name (A-Z)";

    public override int Compare(Game x, Game y) =>
        string.Compare(x.Name, y.Name, StringComparison.OrdinalIgnoreCase);
}
