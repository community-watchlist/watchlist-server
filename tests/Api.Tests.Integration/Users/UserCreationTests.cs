using System.Net;
using Api.Dtos.Users;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Xunit;

namespace Api.Tests.Integration.Users;

public class UserCreationTests : BaseIntegrationTest, IAsyncLifetime
{
    public UserCreationTests(IntegrationTestWebFactory factory) : base(factory)
    {
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync()
    {
        Context.Watchlists.RemoveRange(Context.Watchlists);
        Context.Users.RemoveRange(Context.Users.IgnoreQueryFilters());
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    [Fact]
    public async Task ShouldCreateUserWithWatchlistOnFirstRequest()
    {
        // Arrange
        var newClerkId = $"user_test_{Guid.NewGuid():N}";
        Client.DefaultRequestHeaders.Add("X-Test-Clerk-Id", newClerkId);

        // Act
        var response = await Client.GetAsync("users/me");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dto = await ReadFromJsonAsync<UserDto>(response);
        dto.Should().NotBeNull();
        dto!.Username.Should().Be($"user_{newClerkId[..12]}");
        dto.Email.Should().Be($"{newClerkId}@test.com");

        var dbUser = await Context.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.ClerkId == newClerkId);

        dbUser.Should().NotBeNull();

        var dbWatchlist = await Context.Watchlists
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.UserId == dbUser!.Id);

        dbWatchlist.Should().NotBeNull();
        dbWatchlist!.IsPublic.Should().BeTrue();
    }
}