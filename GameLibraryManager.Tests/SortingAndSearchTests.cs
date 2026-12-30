using GameLibraryManager.Models;
using GameLibraryManager.Utilities;

namespace GameLibraryManager.Tests;

public class SortingAndSearchTests
{
    private readonly ServiceFixture _fixture = new();

    private void SeedThreePlayers()
    {
        Player alice = _fixture.AddPlayer("alice");
        Player bobby = _fixture.AddPlayer("bobby");
        Player carol = _fixture.AddPlayer("carol");
        Game game = _fixture.AddGame("Space Run");

        _fixture.Statistics.RecordStatistics(alice.Id, game.Id, 10, 900);
        _fixture.Statistics.RecordStatistics(bobby.Id, game.Id, 50, 100);
        _fixture.Statistics.RecordStatistics(carol.Id, game.Id, 30, 500);
    }

    [Fact]
    public void SortPlayersByHours_OrdersMostActiveFirst()
    {
        SeedThreePlayers();

        List<PlayerSummary> sorted = _fixture.Sorting.SortPlayersByHours();

        Assert.Equal(new[] { "bobby", "carol", "alice" }, sorted.Select(p => p.Username));
    }

    [Fact]
    public void SortPlayersByHighScore_OrdersBestScoreFirst()
    {
        SeedThreePlayers();

        List<PlayerSummary> sorted = _fixture.Sorting.SortPlayersByHighScore();

        Assert.Equal(new[] { "alice", "carol", "bobby" }, sorted.Select(p => p.Username));
    }

    [Fact]
    public void SortPlayersByHours_EqualHours_BreaksTieByUsername()
    {
        Player zed = _fixture.AddPlayer("zed");
        Player amy = _fixture.AddPlayer("amy");
        Game game = _fixture.AddGame("Space Run");
        _fixture.Statistics.RecordStatistics(zed.Id, game.Id, 5, 1);
        _fixture.Statistics.RecordStatistics(amy.Id, game.Id, 5, 1);

        List<PlayerSummary> sorted = _fixture.Sorting.SortPlayersByHours();

        Assert.Equal(new[] { "amy", "zed" }, sorted.Select(p => p.Username));
    }

    [Fact]
    public void SortGamesByName_IsAlphabeticalAndCaseInsensitive()
    {
        _fixture.AddGame("Zelda Quest");
        _fixture.AddGame("alpha Strike");
        _fixture.AddGame("Mario Kart");

        List<Game> sorted = _fixture.Sorting.SortGamesByName();

        Assert.Equal(new[] { "alpha Strike", "Mario Kart", "Zelda Quest" }, sorted.Select(g => g.Name));
    }

    [Theory]
    [InlineData(new[] { 5, 3, 9, 1, 7 })]
    [InlineData(new[] { 1, 2, 3 })]
    [InlineData(new[] { 3, 2, 1 })]
    [InlineData(new int[0])]
    public void ManualSorts_MatchBuiltInSort(int[] input)
    {
        List<int> expected = SortAlgorithms.BuiltInSort(input, (a, b) => a.CompareTo(b));

        Assert.Equal(expected, SortAlgorithms.InsertionSort(input, (a, b) => a.CompareTo(b)));
        Assert.Equal(expected, SortAlgorithms.BubbleSort(input, (a, b) => a.CompareTo(b)));
    }

    [Fact]
    public void BinarySearch_FindsExistingKeyAndRejectsMissingKey()
    {
        var sorted = new List<int> { 2, 4, 6, 8, 10 };

        Assert.Equal(3, SearchAlgorithms.BinarySearch(sorted, 8, x => x));
        Assert.Equal(-1, SearchAlgorithms.BinarySearch(sorted, 7, x => x));
    }

    [Fact]
    public void LinearSearch_ReturnsFirstMatchIndex()
    {
        var items = new List<string> { "a", "b", "c", "b" };

        Assert.Equal(1, SearchAlgorithms.LinearSearch(items, s => s == "b"));
        Assert.Equal(-1, SearchAlgorithms.LinearSearch(items, s => s == "z"));
    }
}
