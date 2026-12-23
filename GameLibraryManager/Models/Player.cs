namespace GameLibraryManager.Models;

/// <summary>A registered player.</summary>
public class Player : Person
{
    private string _username = string.Empty;

    public string Username
    {
        get => _username;
        set => _username = RequireText(value, nameof(Username));
    }

    public DateTime RegistrationDate { get; set; } = DateTime.Now;

    public override string GetSummary() =>
        $"[{Id}] {Username} - {FullName} ({Email})";
}
