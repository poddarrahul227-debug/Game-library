using GameLibraryManager.Models;

namespace GameLibraryManager.Interfaces;

/// <summary>Factory that creates validated domain objects.</summary>
public interface IEntityFactory
{
    Player CreatePlayer(int id, string? username, string? fullName, string? email, DateTime? registeredOn = null);
    Game CreateGame(int id, string? name, string? genre, int releaseYear, string? description);
    PlayerStatistics CreateStatistics(int id, int playerId, int gameId, double hoursPlayed, int highScore, DateTime? lastPlayed = null);
}
