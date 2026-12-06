using System.Net;
using System.Net.Http.Json;
using Api.Dtos.Watchlists;
using Domain.Users;
using Domain.Watchlists;
using Domain.Watchlists.Banner;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Users;
using Tests.Data.Watchlists;
using Xunit;

namespace Api.Tests.Integration.Users;

public class UserWatchlistTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly User _firstTestUser;
    private readonly Watchlist _firstTestWatchlist;
    private readonly WatchlistBanner _firstTestBanner;
    private readonly WatchlistBanner _secondTestBanner;
    private readonly string _myWatchlistRoute;
    private readonly string _myWatchlistBannerRoute;
    private readonly string _publicWatchlistRoute;

    public UserWatchlistTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstTestUser = UsersTestData.FirstTestUser();
        _firstTestWatchlist = WatchlistsTestData.FirstTestWatchlist(_firstTestUser.Id);
        _firstTestBanner = WatchlistsTestData.FirstTestWatchlistBanner(_firstTestWatchlist.Id);
        _secondTestBanner = WatchlistsTestData.SecondTestWatchlistBanner(_firstTestWatchlist.Id);
        _myWatchlistRoute = "users/me/watchlist";
        _myWatchlistBannerRoute = "users/me/watchlist/banner";
        _publicWatchlistRoute = $"users/{_firstTestUser.Username}/watchlist";
    }

    public async Task InitializeAsync()
    {
        await Context.Users.AddAsync(_firstTestUser);
        await Context.Watchlists.AddAsync(_firstTestWatchlist);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.WatchlistBanners.RemoveRange(Context.WatchlistBanners);
        Context.Watchlists.RemoveRange(Context.Watchlists);
        Context.Users.RemoveRange(Context.Users.IgnoreQueryFilters());
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    [Fact]
    public async Task ShouldGetMyWatchlist()
    {
        // Act
        var response = await Client.GetAsync(_myWatchlistRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dto = await ReadFromJsonAsync<WatchlistDto>(response);
        dto.Should().NotBeNull();
        dto!.Id.Should().Be(_firstTestWatchlist.Id.Value);
        dto.UserId.Should().Be(_firstTestUser.Id.Value);
        dto.IsPublic.Should().Be(_firstTestWatchlist.IsPublic);
        dto.BannerUrl.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotGetMyWatchlistBecauseUnauthorized()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await client.GetAsync(_myWatchlistRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
    
    [Fact]
    public async Task ShouldUpdateMyWatchlist()
    {
        // Arrange
        var request = new UpdateWatchlistDto(false);

        // Act
        var response = await Client.PutAsJsonAsync(_myWatchlistRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var dto = await ReadFromJsonAsync<WatchlistDto>(response);
        dto.Should().NotBeNull();
        dto!.Id.Should().Be(_firstTestWatchlist.Id.Value);
        dto.IsPublic.Should().BeFalse();

        var dbWatchlist = await Context.Watchlists
            .AsNoTracking()
            .SingleAsync(x => x.Id == _firstTestWatchlist.Id);

        dbWatchlist.IsPublic.Should().BeFalse();
    }

    [Fact]
    public async Task ShouldNotUpdateMyWatchlistBecauseUnauthorized()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();
        var request = new UpdateWatchlistDto(false);

        // Act
        var response = await client.PutAsJsonAsync(_myWatchlistRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ShouldGetPublicUserWatchlist()
    {
        // Arrange
        await SeedBannerAsync();
        var client = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await client.GetAsync(_publicWatchlistRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dto = await ReadFromJsonAsync<WatchlistDto>(response);
        dto.Should().NotBeNull();
        dto!.Id.Should().Be(_firstTestWatchlist.Id.Value);
        dto.UserId.Should().Be(_firstTestUser.Id.Value);
        dto.IsPublic.Should().BeTrue();
        dto.BannerUrl.Should().Be(_firstTestBanner.FileUrl);
    }

    [Fact]
    public async Task ShouldGetPrivateUserWatchlistMetadata()
    {
        // Arrange
        await Client.PutAsJsonAsync(_myWatchlistRoute, new UpdateWatchlistDto(false));
        var client = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await client.GetAsync(_publicWatchlistRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dto = await ReadFromJsonAsync<WatchlistDto>(response);
        dto.Should().NotBeNull();
        dto!.Id.Should().Be(_firstTestWatchlist.Id.Value);
        dto.IsPublic.Should().BeFalse();
    }

    [Fact]
    public async Task ShouldNotGetPublicUserWatchlistBecauseUserNotFound()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await client.GetAsync($"users/non_existent_username_{Guid.NewGuid():N}/watchlist");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldCreateWatchlistBanner()
    {
        // Arrange
        var request = new UpdateWatchlistBannerDto(
            _firstTestBanner.OriginalFileName,
            _firstTestBanner.FileUrl);

        // Act
        var response = await Client.PutAsJsonAsync(_myWatchlistBannerRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var dto = await ReadFromJsonAsync<WatchlistBannerDto>(response);
        dto.Should().NotBeNull();
        dto!.OriginalFileName.Should().Be(_firstTestBanner.OriginalFileName);
        dto.FileUrl.Should().Be(_firstTestBanner.FileUrl);

        var dbBanner = await Context.WatchlistBanners
            .AsNoTracking()
            .SingleAsync(x => x.WatchlistId == _firstTestWatchlist.Id);

        dbBanner.OriginalFileName.Should().Be(_firstTestBanner.OriginalFileName);
        dbBanner.FileUrl.Should().Be(_firstTestBanner.FileUrl);
    }

    [Fact]
    public async Task ShouldUpdateExistingWatchlistBanner()
    {
        // Arrange
        await SeedBannerAsync();
        var request = new UpdateWatchlistBannerDto(
            _secondTestBanner.OriginalFileName,
            _secondTestBanner.FileUrl);

        // Act
        var response = await Client.PutAsJsonAsync(_myWatchlistBannerRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var dto = await ReadFromJsonAsync<WatchlistBannerDto>(response);
        dto.Should().NotBeNull();
        dto!.OriginalFileName.Should().Be(_secondTestBanner.OriginalFileName);
        dto.FileUrl.Should().Be(_secondTestBanner.FileUrl);

        var dbBanner = await Context.WatchlistBanners
            .AsNoTracking()
            .SingleAsync(x => x.WatchlistId == _firstTestWatchlist.Id);

        dbBanner.OriginalFileName.Should().Be(_secondTestBanner.OriginalFileName);
        dbBanner.FileUrl.Should().Be(_secondTestBanner.FileUrl);
    }

    [Fact]
    public async Task ShouldNotUpdateWatchlistBannerBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new UpdateWatchlistBannerDto("", "invalid-url");

        // Act
        var response = await Client.PutAsJsonAsync(_myWatchlistBannerRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dbBanner = await Context.WatchlistBanners
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.WatchlistId == _firstTestWatchlist.Id);

        dbBanner.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotUpdateWatchlistBannerBecauseUnauthorized()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();
        var request = new UpdateWatchlistBannerDto(
            _firstTestBanner.OriginalFileName,
            _firstTestBanner.FileUrl);

        // Act
        var response = await client.PutAsJsonAsync(_myWatchlistBannerRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ShouldDeleteWatchlistBanner()
    {
        // Arrange
        await SeedBannerAsync();

        // Act
        var response = await Client.DeleteAsync(_myWatchlistBannerRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var dbBanner = await Context.WatchlistBanners
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.WatchlistId == _firstTestWatchlist.Id);

        dbBanner.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotDeleteWatchlistBannerBecauseBannerNotFound()
    {
        // Act
        var response = await Client.DeleteAsync(_myWatchlistBannerRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldNotDeleteWatchlistBannerBecauseUnauthorized()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await client.DeleteAsync(_myWatchlistBannerRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private async Task SeedBannerAsync()
    {
        await Context.WatchlistBanners.AddAsync(_firstTestBanner);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
}