using System.Net;
using System.Net.Http.Json;
using Api.Dtos.Watchlists;
using Domain.Titles;
using Domain.Users;
using Domain.Watchlists;
using Domain.Watchlists.Items;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Titles;
using Tests.Data.Users;
using Tests.Data.Watchlists;
using Xunit;

namespace Api.Tests.Integration.Users;

public class UserWatchlistItemsTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly User _firstTestUser;
    private readonly User _secondTestUser;
    private readonly Watchlist _firstTestWatchlist;
    private readonly Watchlist _secondTestWatchlist;
    private readonly Title _firstTestTitle;
    private readonly Title _secondTestTitle;
    private readonly WatchlistItem _firstTestItem;
    private readonly WatchlistItem _secondTestItem;
    private readonly WatchlistItem _otherUserItem;
    private readonly string _myItemsRoute;
    private readonly string _publicItemsRoute;

    public UserWatchlistItemsTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstTestUser = UsersTestData.FirstTestUser();
        _secondTestUser = UsersTestData.SecondTestUser();
        _firstTestWatchlist = WatchlistsTestData.FirstTestWatchlist(_firstTestUser.Id);
        _secondTestWatchlist = WatchlistsTestData.FirstTestWatchlist(_secondTestUser.Id);
        _firstTestTitle = TitlesTestData.FirstTestTitle();
        _secondTestTitle = TitlesTestData.SecondTestTitle();
        _firstTestItem = WatchlistsTestData.FirstTestWatchlistItem(_firstTestWatchlist.Id, _firstTestTitle.Id);
        _secondTestItem = WatchlistsTestData.SecondTestWatchlistItem(_firstTestWatchlist.Id, _secondTestTitle.Id);
        _otherUserItem = WatchlistsTestData.ThirdTestWatchlistItem(_secondTestWatchlist.Id, _secondTestTitle.Id);
        _myItemsRoute = "users/me/watchlist/items";
        _publicItemsRoute = $"users/{_firstTestUser.Username}/watchlist/items";
    }

    public async Task InitializeAsync()
    {
        await Context.Users.AddRangeAsync(_firstTestUser, _secondTestUser);
        await Context.Watchlists.AddRangeAsync(_firstTestWatchlist, _secondTestWatchlist);
        await Context.Titles.AddRangeAsync(_firstTestTitle, _secondTestTitle);
        await Context.WatchlistItems.AddRangeAsync(_firstTestItem, _otherUserItem);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.WatchlistItems.RemoveRange(Context.WatchlistItems.IgnoreQueryFilters());
        Context.Watchlists.RemoveRange(Context.Watchlists.IgnoreQueryFilters());
        Context.Titles.RemoveRange(Context.Titles.IgnoreQueryFilters());
        Context.Users.RemoveRange(Context.Users.IgnoreQueryFilters());
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    [Fact]
    public async Task ShouldGetMyWatchlistItems()
    {
        // Act
        var response = await Client.GetAsync(_myItemsRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dtos = await ReadFromJsonAsync<List<WatchlistItemDto>>(response);
        dtos.Should().NotBeNull();
        
        var dbItems = await Context.WatchlistItems
            .AsNoTracking()
            .Include(x => x.Title)
            .Where(x => x.WatchlistId == _firstTestWatchlist.Id)
            .ToListAsync();
        
        dtos.Should().HaveCount(dbItems.Count);
        dtos.Should().BeEquivalentTo(dbItems.Select(WatchlistItemDto.FromDomainModel));
    }

    [Fact]
    public async Task ShouldNotGetMyWatchlistItemsBecauseUnauthorized()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await client.GetAsync(_myItemsRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ShouldGetMyWatchlistItemById()
    {
        // Act
        var response = await Client.GetAsync($"{_myItemsRoute}/{_firstTestItem.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dto = await ReadFromJsonAsync<WatchlistItemDto>(response);
        dto.Should().NotBeNull();
        dto!.Id.Should().Be(_firstTestItem.Id.Value);
        dto.TitleInfo.Id.Should().Be(_firstTestTitle.Id.Value);
    }

    [Fact]
    public async Task ShouldNotGetMyWatchlistItemByIdBecauseItemNotFound()
    {
        // Act
        var response = await Client.GetAsync($"{_myItemsRoute}/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldNotGetMyWatchlistItemByIdBecauseBelongsToAnotherUser()
    {
        // Act
        var response = await Client.GetAsync($"{_myItemsRoute}/{_otherUserItem.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldNotGetMyWatchlistItemByIdBecauseUnauthorized()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await client.GetAsync($"{_myItemsRoute}/{_firstTestItem.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ShouldCreateMyWatchlistItem()
    {
        // Arrange
        var request = new CreateWatchlistItemDto(
            TitleId: _secondTestTitle.Id.Value,
            Status: _secondTestItem.Status.ToString(),
            Progress: _secondTestItem.Progress,
            Tags: _secondTestItem.Tags,
            Notes: _secondTestItem.Notes,
            StartedAt: _secondTestItem.Attributes?.StartedAt,
            FinishedAt: _secondTestItem.Attributes?.FinishedAt);

        // Act
        var response = await Client.PostAsJsonAsync(_myItemsRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var dto = await ReadFromJsonAsync<WatchlistItemDto>(response);
        dto.Should().NotBeNull();
        dto!.WatchlistId.Should().Be(_firstTestWatchlist.Id.Value);
        dto.Status.Should().Be(_secondTestItem.Status.ToString());
        dto.Progress.Should().Be(_secondTestItem.Progress);
        dto.Tags.Should().Be(_secondTestItem.Tags);
        dto.Notes.Should().Be(_secondTestItem.Notes);
        dto.TitleInfo.Id.Should().Be(_secondTestTitle.Id.Value);
        dto.TitleInfo.Title.Should().Be(_secondTestTitle.OriginalTitle);
        dto.Attributes!.StartedAt.Should().Be(_secondTestItem.Attributes!.StartedAt);
        dto.Attributes.FinishedAt.Should().Be(_secondTestItem.Attributes.FinishedAt);

        var dbItem = await Context.WatchlistItems
            .AsNoTracking()
            .SingleAsync(x => x.Id == new WatchlistItemId(dto.Id));

        dbItem.WatchlistId.Should().Be(_firstTestWatchlist.Id);
        dbItem.TitleId.Should().Be(_secondTestTitle.Id);
        dbItem.Status.Should().Be(_secondTestItem.Status);
        dbItem.Progress.Should().Be(_secondTestItem.Progress);
        dbItem.Tags.Should().Be(_secondTestItem.Tags);
        dbItem.Notes.Should().Be(_secondTestItem.Notes);

        dbItem.Attributes.Should().BeEquivalentTo(_secondTestItem.Attributes);
    }

    [Fact]
    public async Task ShouldNotCreateMyWatchlistItemBecauseItemAlreadyExists()
    {
        // Arrange
        var request = new CreateWatchlistItemDto(
            TitleId: _firstTestTitle.Id.Value,
            Status: WatchlistItemStatus.Planned.ToString(),
            Progress: 0,
            Tags: null,
            Notes: null,
            StartedAt: null,
            FinishedAt: null);

        // Act
        var response = await Client.PostAsJsonAsync(_myItemsRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task ShouldNotCreateMyWatchlistItemBecauseTitleNotFound()
    {
        // Arrange
        var request = new CreateWatchlistItemDto(
            TitleId: Guid.NewGuid(),
            Status: WatchlistItemStatus.Planned.ToString(),
            Progress: 0,
            Tags: null,
            Notes: null,
            StartedAt: null,
            FinishedAt: null);

        // Act
        var response = await Client.PostAsJsonAsync(_myItemsRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldNotCreateMyWatchlistItemBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new CreateWatchlistItemDto(
            TitleId: Guid.Empty,
            Status: "InvalidStatus",
            Progress: -5,
            Tags: null,
            Notes: null,
            StartedAt: null,
            FinishedAt: null);

        // Act
        var response = await Client.PostAsJsonAsync(_myItemsRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldNotCreateMyWatchlistItemBecauseUnauthorized()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();
        var request = new CreateWatchlistItemDto(
            TitleId: _secondTestTitle.Id.Value,
            Status: WatchlistItemStatus.Planned.ToString(),
            Progress: 0,
            Tags: null,
            Notes: null,
            StartedAt: null,
            FinishedAt: null);

        // Act
        var response = await client.PostAsJsonAsync(_myItemsRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ShouldUpdateMyWatchlistItem()
    {
        // Arrange
        var request = new UpdateWatchlistItemDto(
            Status: _secondTestItem.Status.ToString(),
            Progress: _secondTestItem.Progress,
            Tags: _secondTestItem.Tags,
            Notes: _secondTestItem.Notes,
            StartedAt: _secondTestItem.Attributes?.StartedAt,
            FinishedAt: _secondTestItem.Attributes?.FinishedAt);

        // Act
        var response = await Client.PutAsJsonAsync($"{_myItemsRoute}/{_firstTestItem.Id.Value}", request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var dto = await ReadFromJsonAsync<WatchlistItemDto>(response);
        dto.Should().NotBeNull();
        dto!.Id.Should().Be(_firstTestItem.Id.Value);
        dto.Status.Should().Be(_secondTestItem.Status.ToString());
        dto.Progress.Should().Be(_secondTestItem.Progress);
        dto.Tags.Should().Be(_secondTestItem.Tags);
        dto.Notes.Should().Be(_secondTestItem.Notes);
        dto.Attributes!.StartedAt.Should().Be(_secondTestItem.Attributes?.StartedAt);
        dto.Attributes.FinishedAt.Should().Be(_secondTestItem.Attributes?.FinishedAt);
        
        var dbItem = await Context.WatchlistItems
            .AsNoTracking()
            .SingleAsync(x => x.Id == _firstTestItem.Id);

        dbItem.Status.Should().Be(_secondTestItem.Status);
        dbItem.Progress.Should().Be(_secondTestItem.Progress);
        dbItem.Tags.Should().Be(_secondTestItem.Tags);
        dbItem.Notes.Should().Be(_secondTestItem.Notes);
        dbItem.Attributes.Should().BeEquivalentTo(_secondTestItem.Attributes);
    }

    [Fact]
    public async Task ShouldNotUpdateMyWatchlistItemBecauseItemNotFound()
    {
        // Arrange
        var request = new UpdateWatchlistItemDto(
            Status: _secondTestItem.Status.ToString(),
            Progress: _secondTestItem.Progress,
            Tags: _secondTestItem.Tags,
            Notes: _secondTestItem.Notes,
            StartedAt: null,
            FinishedAt: null);

        // Act
        var response = await Client.PutAsJsonAsync($"{_myItemsRoute}/{Guid.NewGuid()}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldNotUpdateMyWatchlistItemBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new UpdateWatchlistItemDto(
            Status: "InvalidStatus",
            Progress: -10,
            Tags: null,
            Notes: null,
            StartedAt: null,
            FinishedAt: null);

        // Act
        var response = await Client.PutAsJsonAsync($"{_myItemsRoute}/{_firstTestItem.Id.Value}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldNotUpdateMyWatchlistItemBecauseUnauthorized()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();
        var request = new UpdateWatchlistItemDto(
            Status: _secondTestItem.Status.ToString(),
            Progress: _secondTestItem.Progress,
            Tags: _secondTestItem.Tags,
            Notes: _secondTestItem.Notes,
            StartedAt: null,
            FinishedAt: null);

        // Act
        var response = await client.PutAsJsonAsync($"{_myItemsRoute}/{_firstTestItem.Id.Value}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ShouldDeleteMyWatchlistItem()
    {
        // Act
        var response = await Client.DeleteAsync($"{_myItemsRoute}/{_firstTestItem.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var dbItem = await Context.WatchlistItems
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == _firstTestItem.Id);

        dbItem.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotDeleteMyWatchlistItemBecauseItemNotFound()
    {
        // Act
        var response = await Client.DeleteAsync($"{_myItemsRoute}/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldNotDeleteMyWatchlistItemBecauseUnauthorized()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await client.DeleteAsync($"{_myItemsRoute}/{_firstTestItem.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ShouldGetPublicUserWatchlistItems()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await client.GetAsync(_publicItemsRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dtos = await ReadFromJsonAsync<List<WatchlistItemDto>>(response);
        dtos.Should().NotBeNull();

        var dbItems = await Context.WatchlistItems
            .AsNoTracking()
            .Include(x => x.Title)
            .Where(x => x.WatchlistId == _firstTestWatchlist.Id)
            .ToListAsync();

        dtos!.Should().HaveCount(dbItems.Count);

        foreach (var dto in dtos)
        {
            var dbItem = dbItems.Single(x => x.Id.Value == dto.Id);
            dto.WatchlistId.Should().Be(dbItem.WatchlistId.Value);
            dto.Status.Should().Be(dbItem.Status.ToString());
            dto.Progress.Should().Be(dbItem.Progress);
            dto.Tags.Should().Be(dbItem.Tags);
            dto.Notes.Should().Be(dbItem.Notes);
            dto.TitleInfo.Id.Should().Be(dbItem.TitleId.Value);
            dto.TitleInfo.Title.Should().Be(dbItem.Title!.OriginalTitle);
            dto.Attributes!.StartedAt.Should().Be(dbItem.Attributes!.StartedAt);
            dto.Attributes.FinishedAt.Should().Be(dbItem.Attributes.FinishedAt);
        }
    }

    [Fact]
    public async Task ShouldNotGetPublicUserWatchlistItemsBecauseWatchlistIsPrivate()
    {
        // Arrange
        await Client.PutAsJsonAsync("users/me/watchlist", new UpdateWatchlistDto(false));
        var client = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await client.GetAsync(_publicItemsRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldNotGetPublicUserWatchlistItemsBecauseUserNotFound()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await client.GetAsync($"users/non_existent_{Guid.NewGuid():N}/watchlist/items");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}