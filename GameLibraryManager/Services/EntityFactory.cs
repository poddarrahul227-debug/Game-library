using GameLibraryManager.Interfaces;
using GameLibraryManager.Models;
using GameLibraryManager.Utilities;

namespace GameLibraryManager.Services;

/// <summary>Factory pattern: the only place where domain objects are built and validated.</summary>
public class EntityFactory : IEntityFactory
{
    public Player CreatePlayer(int id, string? username, string? fullName, string? email, DateTime? registeredOn = null)
    {
        DateTime registration = registeredOn.HasValue
            ? Validator.ValidateNotFuture(registeredOn.Value, "Registration date")
            : DateTime.Now;

        return new Player
        {
            Id = id,
            Username = Validator.ValidateUsername(username),
            FullName = Validator.RequireText(fullName, "Full name"),
            Email = Validator.ValidateEmail(email),
            RegistrationDate = registration
        };
    }

    public Game CreateGame(int id, string? name, string? genre, int releaseYear, string? description)
    {
        return new Game
        {
            Id = id,
            Name = Validator.RequireText(name, "Game name"),
            Genre = Validator.RequireText(genre, "Genre", 50),
            ReleaseYear = Validator.ValidateReleaseYear(releaseYear),
            Description = Validator.OptionalText(description, "Description")
        };
    }

    public PlayerStatistics CreateStatistics(int id, int playerId, int gameId, double hoursPlayed, int highScore, DateTime? lastPlayed = null)
    {
        return new PlayerStatistics
        {
            Id = id,
            PlayerId = playerId,
            GameId = gameId,
            TotalHoursPlayed = Validator.ValidateHours(hoursPlayed),
            HighScore = Validator.ValidateScore(highScore),
            LastPlayedDate = Validator.ValidateNotFuture(lastPlayed ?? DateTime.Today, "Last played date")
        };
    }
}
