using GameLibraryManager.Exceptions;
using GameLibraryManager.Models;

namespace GameLibraryManager.Tests;

public class StatisticsServiceTests
{
    private readonly ServiceFixture _fixture = new();

    [Fact]
    public void RecordStatistics_ValidData_CreatesRecord()
    {
        Player player = _fixture.AddPlayer("alice");
        Game game = _fixture.AddGame("Space Run");

        PlayerStatistics stats = _fixture.Statistics.RecordStatistics(player.Id, game.Id, 10, 500);

        Assert.Equal(10, stats.TotalHoursPlayed);
        Assert.Equal(500, stats.HighScore);
        Assert.Single(_fixture.Statistics.GetForPlayer(player.Id));
    }

    [Fact]
    public void RecordStatistics_SamePlayerAndGameTwice_ThrowsDuplicateEntityException()
    {
        Player player = _fixture.AddPlayer("alice");
        Game game = _fixture.AddGame("Space Run");
        _fixture.Statistics.RecordStatistics(player.Id, game.Id, 1, 1);

        Assert.Throws<DuplicateEntityException>(
            () => _fixture.Statistics.RecordStatistics(player.Id, game.Id, 2, 2));
    }

    [Fact]
    public void AddHours_AccumulatesTotalHours()
    {
        Player player = _fixture.AddPlayer("alice");
        Game game = _fixture.AddGame("Space Run");
        _fixture.Statistics.RecordStatistics(player.Id, game.Id, 10, 100);

        PlayerStatistics updated = _fixture.Statistics.AddHours(player.Id, game.Id, 2.5);

        Assert.Equal(12.5, updated.TotalHoursPlayed);
        Assert.Equal(DateTime.Today, updated.LastPlayedDate);
    }

    [Fact]
    public void UpdateStatistics_ReplacesStoredValues()
    {
        Player player = _fixture.AddPlayer("alice");
        Game game = _fixture.AddGame("Space Run");
        _fixture.Statistics.RecordStatistics(player.Id, game.Id, 10, 100);

        _fixture.Statistics.UpdateStatistics(player.Id, game.Id, 20, 900, DateTime.Today);

        PlayerStatistics? stats = _fixture.Statistics.FindStatistics(player.Id, game.Id);
        Assert.NotNull(stats);
        Assert.Equal(20, stats!.TotalHoursPlayed);
        Assert.Equal(900, stats.HighScore);
    }

    [Fact]
    public void UpdateHighScore_HigherScore_IsSaved()
    {
        Player player = _fixture.AddPlayer("alice");
        Game game = _fixture.AddGame("Space Run");
        _fixture.Statistics.RecordStatistics(player.Id, game.Id, 5, 100);

        bool improved = _fixture.Statistics.UpdateHighScore(player.Id, game.Id, 250);

        Assert.True(improved);
        Assert.Equal(250, _fixture.Statistics.FindStatistics(player.Id, game.Id)!.HighScore);
    }

    [Fact]
    public void UpdateHighScore_LowerScore_KeepsOldScore()
    {
        Player player = _fixture.AddPlayer("alice");
        Game game = _fixture.AddGame("Space Run");
        _fixture.Statistics.RecordStatistics(player.Id, game.Id, 5, 300);

        bool improved = _fixture.Statistics.UpdateHighScore(player.Id, game.Id, 100);

        Assert.False(improved);
        Assert.Equal(300, _fixture.Statistics.FindStatistics(player.Id, game.Id)!.HighScore);
    }

    [Fact]
    public void RecordStatistics_NegativeHours_ThrowsValidationException()
    {
        Player player = _fixture.AddPlayer("alice");
        Game game = _fixture.AddGame("Space Run");

        Assert.Throws<ValidationException>(
            () => _fixture.Statistics.RecordStatistics(player.Id, game.Id, -1, 10));
    }

    [Fact]
    public void RecordStatistics_NegativeScore_ThrowsValidationException()
    {
        Player player = _fixture.AddPlayer("alice");
        Game game = _fixture.AddGame("Space Run");

        Assert.Throws<ValidationException>(
            () => _fixture.Statistics.RecordStatistics(player.Id, game.Id, 1, -10));
    }

    [Fact]
    public void RecordStatistics_FutureDate_ThrowsValidationException()
    {
        Player player = _fixture.AddPlayer("alice");
        Game game = _fixture.AddGame("Space Run");

        Assert.Throws<ValidationException>(
            () => _fixture.Statistics.RecordStatistics(player.Id, game.Id, 1, 10, DateTime.Today.AddDays(3)));
    }

    [Fact]
    public void RecordStatistics_NonExistingPlayer_ThrowsEntityNotFoundException()
    {
        Game game = _fixture.AddGame("Space Run");

        Assert.Throws<EntityNotFoundException>(
            () => _fixture.Statistics.RecordStatistics(404, game.Id, 1, 10));
    }

    [Fact]
    public void RecordStatistics_NonExistingGame_ThrowsEntityNotFoundException()
    {
        Player player = _fixture.AddPlayer("alice");

        Assert.Throws<EntityNotFoundException>(
            () => _fixture.Statistics.RecordStatistics(player.Id, 404, 1, 10));
    }

    [Fact]
    public void GetPlayerSummaries_CombinesStatisticsAcrossGames()
    {
        Player player = _fixture.AddPlayer("alice");
        Game first = _fixture.AddGame("Space Run");
        Game second = _fixture.AddGame("Sky Fight");
        _fixture.Statistics.RecordStatistics(player.Id, first.Id, 10, 400);
        _fixture.Statistics.RecordStatistics(player.Id, second.Id, 5, 900);

        PlayerSummary summary = Assert.Single(_fixture.Statistics.GetPlayerSummaries());

        Assert.Equal(15, summary.TotalHours);
        Assert.Equal(900, summary.HighestScore);
        Assert.Equal(2, summary.GamesPlayed);
    }
}
