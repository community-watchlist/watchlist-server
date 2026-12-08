using System.Net;
using System.Net.Http.Json;
using Api.Dtos.Titles;
using Api.Tests.Integration.Titles;
using Domain.Titles;
using Domain.Users;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Titles;
using Tests.Data.Users;
using Xunit;

namespace Api.Tests.Integration.Admin;

public class AdminTitlesTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly User _adminUser;
    private readonly User _regularUser;

    private readonly Title _firstTestTitle;
    private readonly Title _secondTestTitle;

    private readonly string _baseRoute;
    
    public AdminTitlesTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _adminUser = UsersTestData.AdminTestUser();
        _regularUser = UsersTestData.FirstTestUser();
        _firstTestTitle = MovieTitlesTestData.FirstTestMovie();
        _secondTestTitle = AnimeTitlesTestData.SecondTestAnime();
        
        _baseRoute = "admin/titles";

        Client.DefaultRequestHeaders.Remove("X-Test-Clerk-Id");
        Client.DefaultRequestHeaders.Add("X-Test-Clerk-Id", _adminUser.ClerkId);
    }

    public async Task InitializeAsync()
    {
        await Context.Users.AddRangeAsync(_adminUser, _regularUser);
        await Context.Titles.AddAsync(_firstTestTitle);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Users.RemoveRange(Context.Users.IgnoreQueryFilters());
        Context.Titles.RemoveRange(Context.Titles.IgnoreQueryFilters());
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
    
    private async Task SeedSecondTitle()
    {
        await Context.Titles.AddAsync(_secondTestTitle);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
    
    [Fact]
    public async Task ShouldCreateTitle()
    {
        // Arrange
        var request = new CreateTitleDto(
            TitleType: _secondTestTitle.Type.ToString(),
            Provider: _secondTestTitle.Provider,
            ExternalId: _secondTestTitle.ExternalId,
            Title: _secondTestTitle.OriginalTitle,
            Overview: _secondTestTitle.Overview,
            ReleaseStatus: _secondTestTitle.TitleReleaseStatus.ToString());

        // Act
        var response = await Client.PostAsJsonAsync(_baseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseDto = await ReadFromJsonAsync<TitleDto>(response);
        responseDto.Should().NotBeNull();
        responseDto.Type.Should().Be(request.TitleType);
        responseDto.Provider.Should().Be(request.Provider);
        responseDto.Title.Should().Be(request.Title);
        responseDto.Overview.Should().Be(request.Overview);
        responseDto.ReleaseStatus.Should().Be(request.ReleaseStatus);

        var responseDb = await Context.Titles
            .SingleAsync(x => x.Id == new TitleId(responseDto.Id));

        responseDb.Should().NotBeNull();
        TitleAssertions.AssertTitle(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldNotCreateTitleBecauseUnauthorized()
    {
        // Arrange
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        var request = new CreateTitleDto(
            TitleType: _secondTestTitle.Type.ToString(),
            Provider: _secondTestTitle.Provider,
            ExternalId: _secondTestTitle.ExternalId,
            Title: _secondTestTitle.OriginalTitle,
            Overview: _secondTestTitle.Overview,
            ReleaseStatus: _secondTestTitle.TitleReleaseStatus.ToString());

        // Act
        var response = await unauthorizedClient.PostAsJsonAsync(_baseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var responseDb = await Context.Titles
            .SingleOrDefaultAsync(x => x.OriginalTitle == request.Title);

        responseDb.Should().BeNull();
    }
    
    [Fact]
    public async Task ShouldNotCreateTitleBecauseForbidden()
    {
        // Arrange
        Client.DefaultRequestHeaders.Remove("X-Test-Clerk-Id");
        Client.DefaultRequestHeaders.Add("X-Test-Clerk-Id", _regularUser.ClerkId);
        
        var request = new CreateTitleDto(
            TitleType: _secondTestTitle.Type.ToString(),
            Provider: _secondTestTitle.Provider,
            ExternalId: _secondTestTitle.ExternalId,
            Title: _secondTestTitle.OriginalTitle,
            Overview: _secondTestTitle.Overview,
            ReleaseStatus: _secondTestTitle.TitleReleaseStatus.ToString());

        // Act
        var response = await Client.PostAsJsonAsync(_baseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        var responseDb = await Context.Titles
            .SingleOrDefaultAsync(x => x.OriginalTitle == request.Title);

        responseDb.Should().BeNull();
    }
    
    [Fact]
    public async Task ShouldNotCreateTitleBecauseTitleAlreadyExists()
    {
        // Arrange
        var request = new CreateTitleDto(
            TitleType: _secondTestTitle.Type.ToString(),
            Provider: _firstTestTitle.Provider,
            ExternalId: _firstTestTitle.ExternalId,
            Title: _secondTestTitle.OriginalTitle,
            Overview: _secondTestTitle.Overview,
            ReleaseStatus: _secondTestTitle.TitleReleaseStatus.ToString());

        // Act
        var response = await Client.PostAsJsonAsync(_baseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var responseDb = await Context.Titles
            .SingleAsync(x => x.Provider == request.Provider && x.ExternalId == request.ExternalId);

        responseDb.Should().NotBeNull();
    }
    
    [Fact]
    public async Task ShouldNotCreateTitleBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new CreateTitleDto(
            TitleType: "burger",
            Provider: _secondTestTitle.Provider,
            ExternalId: _secondTestTitle.ExternalId,
            Title: "",
            Overview: _secondTestTitle.Overview,
            ReleaseStatus: _secondTestTitle.TitleReleaseStatus.ToString());

        // Act
        var response = await Client.PostAsJsonAsync(_baseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var responseDb = await Context.Titles
            .SingleOrDefaultAsync(x => x.OriginalTitle == request.Title);

        responseDb.Should().BeNull();
    }
    
    [Fact]
    public async Task ShouldUpdateTitle()
    {
        // Arrange
        var request = new UpdateTitleDto(
            TitleType: _secondTestTitle.Type.ToString(),
            Provider: _secondTestTitle.Provider,
            ExternalId: _secondTestTitle.ExternalId,
            Title: _secondTestTitle.OriginalTitle,
            Overview: _secondTestTitle.Overview,
            ReleaseStatus: _secondTestTitle.TitleReleaseStatus.ToString(),
            Attributes: null);

        // Act
        var response = await Client.PutAsJsonAsync($"{_baseRoute}/{_firstTestTitle.Id}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseDto = await ReadFromJsonAsync<TitleDto>(response);
        responseDto.Should().NotBeNull();
        responseDto.Type.Should().Be(request.TitleType);
        responseDto.Provider.Should().Be(request.Provider);
        responseDto.Title.Should().Be(request.Title);
        responseDto.Overview.Should().Be(request.Overview);
        responseDto.ReleaseStatus.Should().Be(request.ReleaseStatus);

        var responseDb = await Context.Titles
            .SingleAsync(x => x.Id == new TitleId(responseDto.Id));

        responseDb.Should().NotBeNull();
        TitleAssertions.AssertTitle(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldNotUpdateTitleBecauseUnauthorized()
    {
        // Arrange
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        var request = new UpdateTitleDto(
            TitleType: _secondTestTitle.Type.ToString(),
            Provider: _secondTestTitle.Provider,
            ExternalId: _secondTestTitle.ExternalId,
            Title: _secondTestTitle.OriginalTitle,
            Overview: _secondTestTitle.Overview,
            ReleaseStatus: _secondTestTitle.TitleReleaseStatus.ToString(),
            Attributes: null);

        // Act
        var response = await unauthorizedClient.PutAsJsonAsync($"{_baseRoute}/{_firstTestTitle.Id}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var responseDb = await Context.Titles
            .SingleOrDefaultAsync(x => x.OriginalTitle == request.Title);

        responseDb.Should().BeNull();
    }
    
    [Fact]
    public async Task ShouldNotUpdateTitleBecauseForbidden()
    {
        // Arrange
        Client.DefaultRequestHeaders.Remove("X-Test-Clerk-Id");
        Client.DefaultRequestHeaders.Add("X-Test-Clerk-Id", _regularUser.ClerkId);
        
        var request = new UpdateTitleDto(
            TitleType: _secondTestTitle.Type.ToString(),
            Provider: _secondTestTitle.Provider,
            ExternalId: _secondTestTitle.ExternalId,
            Title: _secondTestTitle.OriginalTitle,
            Overview: _secondTestTitle.Overview,
            ReleaseStatus: _secondTestTitle.TitleReleaseStatus.ToString(),
            Attributes: null);

        // Act
        var response = await Client.PutAsJsonAsync($"{_baseRoute}/{_firstTestTitle.Id}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        var responseDb = await Context.Titles
            .SingleOrDefaultAsync(x => x.OriginalTitle == request.Title);

        responseDb.Should().BeNull();
    }
    
    [Fact]
    public async Task ShouldNotUpdateTitleBecauseTitleAlreadyExists()
    {
        // Arrange
        await SeedSecondTitle();
        var request = new UpdateTitleDto(
            TitleType: _secondTestTitle.Type.ToString(),
            Provider: _secondTestTitle.Provider,
            ExternalId: _secondTestTitle.ExternalId,
            Title: _secondTestTitle.OriginalTitle,
            Overview: _secondTestTitle.Overview,
            ReleaseStatus: _secondTestTitle.TitleReleaseStatus.ToString(),
            Attributes: null);

        // Act
        var response = await Client.PutAsJsonAsync($"{_baseRoute}/{_firstTestTitle.Id}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var responseDb = await Context.Titles
            .SingleAsync(x => x.Provider == request.Provider && x.ExternalId == request.ExternalId);

        responseDb.Should().NotBeNull();
    }
    
    [Fact]
    public async Task ShouldNotUpdateTitleBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new UpdateTitleDto(
            TitleType: "burger",
            Provider: _secondTestTitle.Provider,
            ExternalId: _secondTestTitle.ExternalId,
            Title: "",
            Overview: _secondTestTitle.Overview,
            ReleaseStatus: _secondTestTitle.TitleReleaseStatus.ToString(),
            Attributes: null);

        // Act
        var response = await Client.PutAsJsonAsync($"{_baseRoute}/{_firstTestTitle.Id}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var responseDb = await Context.Titles
            .SingleOrDefaultAsync(x => x.OriginalTitle == request.Title);

        responseDb.Should().BeNull();
    }
    
    [Fact]
    public async Task ShouldDeleteTitle()
    {
        // Arrange
        var titleId = _firstTestTitle.Id;
        
        // Act
        var response = await Client.DeleteAsync($"{_baseRoute}/{titleId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var responseDb = await Context.Titles
            .SingleOrDefaultAsync(x => x.Id == _firstTestTitle.Id);

        responseDb.Should().BeNull();
    }
    
    [Fact]
    public async Task ShouldNotDeleteTitleBecauseUnauthorized()
    {
        // Arrange
        var titleId = _firstTestTitle.Id;
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await unauthorizedClient.DeleteAsync($"{_baseRoute}/{titleId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var responseDb = await Context.Titles
            .SingleOrDefaultAsync(x => x.Id == titleId);

        responseDb.Should().NotBeNull();
    }
    
    [Fact]
    public async Task ShouldNotDeleteTitleBecauseForbidden()
    {
        // Arrange
        var titleId = _firstTestTitle.Id;
        Client.DefaultRequestHeaders.Remove("X-Test-Clerk-Id");
        Client.DefaultRequestHeaders.Add("X-Test-Clerk-Id", _regularUser.ClerkId);

        // Act
        var response = await Client.DeleteAsync($"{_baseRoute}/{titleId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        var responseDb = await Context.Titles
            .SingleOrDefaultAsync(x => x.Id == titleId);
        
        responseDb.Should().NotBeNull();
    }

    [Fact]
    public async Task ShouldNotDeleteTitleBecauseTitleNotFound()
    {
        // Act
        var response = await Client.DeleteAsync($"{_baseRoute}/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    
    [Fact]
    public async Task ShouldRefreshTitle()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestTitle.Id);
        title.Update(
            title.Type,
            title.Provider,
            title.ExternalId,
            title.OriginalTitle,
            title.Overview,
            title.TitleReleaseStatus,
            DateTime.UtcNow.AddHours(-5),
            title.Attributes);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        // Act
        var response = await Client.PostAsync($"{_baseRoute}/{title.Id}/refresh", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseDto = await ReadFromJsonAsync<TitleDto>(response);
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));

        var responseDb = await Context.Titles
            .SingleAsync(x => x.Id == new TitleId(responseDto.Id));

        responseDb.Should().NotBeNull();
        TitleAssertions.AssertTitle(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldNotRefreshTitleBecauseUnauthorized()
    {
        // Arrange
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestTitle.Id);
        title.Update(
            title.Type,
            title.Provider,
            title.ExternalId,
            title.OriginalTitle,
            title.Overview,
            title.TitleReleaseStatus,
            DateTime.UtcNow.AddHours(-5),
            title.Attributes);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        // Act
        var response = await unauthorizedClient.PostAsync($"{_baseRoute}/{title.Id}/refresh", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var responseDb = await Context.Titles
            .SingleOrDefaultAsync(x => x.Id == title.Id);

        responseDb.Should().NotBeNull();
        responseDb.FetchedAt.Should().NotBeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }
    
    [Fact]
    public async Task ShouldNotRefreshTitleBecauseForbidden()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestTitle.Id);
        title.Update(
            title.Type,
            title.Provider,
            title.ExternalId,
            title.OriginalTitle,
            title.Overview,
            title.TitleReleaseStatus,
            DateTime.UtcNow.AddHours(-5),
            title.Attributes);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
        
        Client.DefaultRequestHeaders.Remove("X-Test-Clerk-Id");
        Client.DefaultRequestHeaders.Add("X-Test-Clerk-Id", _regularUser.ClerkId);

        // Act
        var response = await Client.PostAsync($"{_baseRoute}/{title.Id}/refresh", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        var responseDb = await Context.Titles
            .SingleOrDefaultAsync(x => x.Id == title.Id);

        responseDb.Should().NotBeNull();
        responseDb.FetchedAt.Should().NotBeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }
    
    [Fact]
    public async Task ShouldNotRefreshTitleBecauseTitleAlreadyExists()
    {
        // Act
        var response = await Client.PostAsync($"{_baseRoute}/{Guid.NewGuid()}/refresh", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}