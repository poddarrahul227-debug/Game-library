using GameLibraryManager.Models;

namespace GameLibraryManager.Strategies;

/// <summary>Orders players by total hours played, most active first.</summary>
public class PlayerHoursSortStrategy : ManualSortStrategy<PlayerSummary>
{
    public override string Name => "Total hours played (highest first)";

    public override int Compare(PlayerSummary x, PlayerSummary y)
    {
        int result = y.TotalHours.CompareTo(x.TotalHours);
        return result != 0
            ? result
            : string.Compare(x.Username, y.Username, StringComparison.OrdinalIgnoreCase);
    }
}
