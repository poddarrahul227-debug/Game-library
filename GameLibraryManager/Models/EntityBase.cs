using GameLibraryManager.Interfaces;

namespace GameLibraryManager.Models;

/// <summary>Abstract base class for all stored records (inheritance + polymorphism).</summary>
public abstract class EntityBase : IEntity
{
    public int Id { get; set; }
    public bool IsArchived { get; set; }

    /// <summary>Returns a one-line description; every subclass overrides it.</summary>
    public abstract string GetSummary();

    public override string ToString() => GetSummary();

    /// <summary>Guard used by property setters to keep objects in a valid state.</summary>
    protected static string RequireText(string? value, string propertyName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"{propertyName} cannot be empty.", propertyName);
        }

        return value.Trim();
    }
}
