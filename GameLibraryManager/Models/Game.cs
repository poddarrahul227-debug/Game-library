namespace GameLibraryManager.Models;

/// <summary>A game in the library.</summary>
public class Game : EntityBase
{
    private string _name = string.Empty;
    private string _genre = string.Empty;
    private int _releaseYear = 2000;
    private string _description = string.Empty;

    public string Name
    {
        get => _name;
        set => _name = RequireText(value, nameof(Name));
    }

    public string Genre
    {
        get => _genre;
        set => _genre = RequireText(value, nameof(Genre));
    }

    public int ReleaseYear
    {
        get => _releaseYear;
        set
        {
            if (value < 1900 || value > 9999)
            {
                throw new ArgumentOutOfRangeException(nameof(ReleaseYear), "Release year is out of range.");
            }

            _releaseYear = value;
        }
    }

    public string Description
    {
        get => _description;
        set => _description = value?.Trim() ?? string.Empty;
    }

    public override string GetSummary() =>
        $"[{Id}] {Name} ({Genre}, {ReleaseYear})";
}
