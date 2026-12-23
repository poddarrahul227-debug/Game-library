namespace GameLibraryManager.Models;

/// <summary>Gameplay statistics linking one player to one game.</summary>
public class PlayerStatistics : EntityBase
{
    private double _totalHoursPlayed;
    private int _highScore;

    public int PlayerId { get; set; }
    public int GameId { get; set; }

    public double TotalHoursPlayed
    {
        get => _totalHoursPlayed;
        set
        {
            if (double.IsNaN(value) || value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(TotalHoursPlayed), "Hours cannot be negative.");
            }

            _totalHoursPlayed = value;
        }
    }

    public int HighScore
    {
        get => _highScore;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(HighScore), "High score cannot be negative.");
            }

            _highScore = value;
        }
    }

    public DateTime LastPlayedDate { get; set; } = DateTime.Today;

    /// <summary>Adds extra playing time and refreshes the last played date.</summary>
    public void AddHours(double hours)
    {
        if (double.IsNaN(hours) || hours <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(hours), "Hours to add must be greater than zero.");
        }

        TotalHoursPlayed += hours;
        LastPlayedDate = DateTime.Today;
    }

    /// <summary>Replaces the high score only if the new score is higher. Returns true if it changed.</summary>
    public bool TryUpdateHighScore(int score)
    {
        if (score <= HighScore)
        {
            return false;
        }

        HighScore = score;
        LastPlayedDate = DateTime.Today;
        return true;
    }

    public override string GetSummary() =>
        $"[Player {PlayerId} | Game {GameId}] Hours: {TotalHoursPlayed:F1}, High score: {HighScore}";
}
