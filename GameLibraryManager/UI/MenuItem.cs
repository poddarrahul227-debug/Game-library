namespace GameLibraryManager.UI;

/// <summary>One selectable entry in a console menu.</summary>
public sealed record MenuItem(string Label, Action Action);
