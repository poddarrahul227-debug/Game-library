namespace GameLibraryManager.Models;

/// <summary>Abstract person with a full name and email address.</summary>
public abstract class Person : EntityBase
{
    private string _fullName = string.Empty;
    private string _email = string.Empty;

    public string FullName
    {
        get => _fullName;
        set => _fullName = RequireText(value, nameof(FullName));
    }

    public string Email
    {
        get => _email;
        set => _email = RequireText(value, nameof(Email));
    }
}
