using GameLibraryManager.Exceptions;
using GameLibraryManager.Models;

namespace GameLibraryManager.Tests;

public class PlayerServiceTests
{
    private readonly ServiceFixture _fixture = new();

    [Fact]
    public void Register_ValidPlayer_IsStoredWithGeneratedId()
    {
        Player player = _fixture.Players.Register("alice_01", "Alice Adams", "alice@example.com");

        Assert.Equal(1, player.Id);
        Assert.Equal("alice_01", player.Username);
        Assert.Single(_fixture.Players.GetActivePlayers());
    }

    [Fact]
    public void Register_MultiplePlayers_GetUniqueIncreasingIds()
    {
        Player first = _fixture.AddPlayer("alice");
        Player second = _fixture.AddPlayer("bobby");

        Assert.NotEqual(first.Id, second.Id);
        Assert.True(second.Id > first.Id);
    }

    [Fact]
    public void RegisterPlayer_DuplicatePlayerId_ThrowsDuplicateEntityException()
    {
        Player first = _fixture.Factory.CreatePlayer(5, "alice", "Alice A", "alice@example.com");
        Player second = _fixture.Factory.CreatePlayer(5, "bobby", "Bob B", "bob@example.com");

        _fixture.Players.RegisterPlayer(first);

        Assert.Throws<DuplicateEntityException>(() => _fixture.Players.RegisterPlayer(second));
    }

    [Fact]
    public void Register_DuplicateUsername_IgnoringCase_ThrowsDuplicateEntityException()
    {
        _fixture.AddPlayer("alice");

        Assert.Throws<DuplicateEntityException>(
            () => _fixture.Players.Register("ALICE", "Other Person", "other@example.com"));
    }

    [Theory]
    [InlineData("plainaddress")]
    [InlineData("missing@tld")]
    [InlineData("@nouser.com")]
    [InlineData("   ")]
    public void Register_InvalidEmail_ThrowsValidationException(string email)
    {
        Assert.Throws<ValidationException>(
            () => _fixture.Players.Register("alice", "Alice Adams", email));
    }

    [Theory]
    [InlineData("")]
    [InlineData("ab")]
    [InlineData("has space")]
    public void Register_InvalidUsername_ThrowsValidationException(string username)
    {
        Assert.Throws<ValidationException>(
            () => _fixture.Players.Register(username, "Alice Adams", "alice@example.com"));
    }

    [Fact]
    public void FindById_ExistingPlayer_ReturnsPlayer()
    {
        _fixture.AddPlayer("alice");
        Player bob = _fixture.AddPlayer("bobby");
        _fixture.AddPlayer("carol");

        Player? found = _fixture.Players.FindById(bob.Id);

        Assert.NotNull(found);
        Assert.Equal("bobby", found!.Username);
    }

    [Fact]
    public void FindById_NonExistingPlayer_ReturnsNull()
    {
        _fixture.AddPlayer("alice");

        Assert.Null(_fixture.Players.FindById(999));
    }

    [Fact]
    public void SearchByUsername_PartialMatch_ReturnsOnlyMatchingPlayers()
    {
        _fixture.AddPlayer("alice");
        _fixture.AddPlayer("alicia");
        _fixture.AddPlayer("bobby");

        var results = _fixture.Players.SearchByUsername("ali");

        Assert.Equal(2, results.Count);
        Assert.All(results, p => Assert.Contains("ali", p.Username));
    }

    [Fact]
    public void ArchivePlayer_HidesPlayerFromActiveList()
    {
        Player player = _fixture.AddPlayer("alice");

        _fixture.Players.ArchivePlayer(player.Id);

        Assert.Empty(_fixture.Players.GetActivePlayers());
        Assert.Null(_fixture.Players.FindById(player.Id));
    }

    [Fact]
    public void UpdatePlayer_ChangesOnlySuppliedFields()
    {
        Player player = _fixture.AddPlayer("alice");

        _fixture.Players.UpdatePlayer(player.Id, null, "Alice Updated", "");

        Player updated = _fixture.Players.GetExisting(player.Id);
        Assert.Equal("alice", updated.Username);
        Assert.Equal("Alice Updated", updated.FullName);
        Assert.Equal("alice@example.com", updated.Email);
    }
}
