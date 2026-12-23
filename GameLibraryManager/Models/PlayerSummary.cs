namespace GameLibraryManager.Models;

/// <summary>Read-only aggregate of one player's statistics across all games (used for sorting and reports).</summary>
public class PlayerSummary
{
    public int PlayerId { get; init; }
    public string Username { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public double TotalHours { get; init; }
    public int HighestScore { get; init; }
    public int GamesPlayed { get; init; }
}
