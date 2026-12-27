using GameLibraryManager.Models;

namespace GameLibraryManager.Strategies;

/// <summary>Orders players by their highest score, best first.</summary>
public class PlayerHighScoreSortStrategy : ManualSortStrategy<PlayerSummary>
{
    public override string Name => "Highest score (highest first)";

    public override int Compare(PlayerSummary x, PlayerSummary y)
    {
        int result = y.HighestScore.CompareTo(x.HighestScore);
        return result != 0
            ? result
            : string.Compare(x.Username, y.Username, StringComparison.OrdinalIgnoreCase);
    }
}
