using System.Net;
using System.Net.Http.Json;
using Api.Dtos.Episodes;
using Api.Tests.Integration.Titles;
using Domain.Episodes;
using Domain.Titles;
using Domain.Titles.Properties;
using Domain.Users;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Titles;
using Tests.Data.Users;
using Xunit;

namespace Api.Tests.Integration.Admin;

public class AdminEpisodesTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly User _adminUser;
    private readonly User _regularUser;

    private readonly Title _firstTestTitle;
    private readonly TitleProperties _firstTestTitleProperties;
    private readonly Episode _firstTestEpisode;
    private readonly Episode _secondTestEpisode;

    private readonly string _baseRoute;
    
    public AdminEpisodesTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _adminUser = UsersTestData.AdminTestUser();
        _regularUser = UsersTestData.FirstTestUser();
        _firstTestTitle = AnimeTitlesTestData.FirstTestAnime();
        _firstTestTitleProperties = TitlePropertiesTestData.FirstTestTitleProperties(_firstTestTitle.Id);
        _firstTestEpisode = AnimeEpisodesTestData.FirstTestEpisodeOfFirstAnime(_firstTestTitle.Id);
        _secondTestEpisode = AnimeEpisodesTestData.SecondTestEpisodeOfFirstAnime(_firstTestTitle.Id);
        
        _baseRoute = "admin/episodes";

        Client.DefaultRequestHeaders.Remove("X-Test-Clerk-Id");
        Client.DefaultRequestHeaders.Add("X-Test-Clerk-Id", _adminUser.ClerkId);
    }

    public async Task InitializeAsync()
    {
        await Context.Users.AddRangeAsync(_adminUser, _regularUser);
        await Context.Titles.AddAsync(_firstTestTitle);
        await Context.TitleProperties.AddAsync(_firstTestTitleProperties);
        await Context.Episodes.AddAsync(_firstTestEpisode);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Users.RemoveRange(Context.Users.IgnoreQueryFilters());
        Context.Episodes.RemoveRange(Context.Episodes.IgnoreQueryFilters());
        Context.Titles.RemoveRange(Context.Titles.IgnoreQueryFilters());
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
    
    private async Task SeedSecondEpisode()
    {
        await Context.Episodes.AddAsync(_secondTestEpisode);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
    
    [Fact]
    public async Task ShouldCreateEpisode()
    {
        // Arrange
        var request = new CreateEpisodeDto(
            TitleId: _firstTestTitle.Id.Value,
            Provider: _secondTestEpisode.Provider,
            ExternalId: _secondTestEpisode.ExternalId,
            Title: _secondTestEpisode.OriginalTitle,
            Overview: _secondTestEpisode.Overview,
            Position: _secondTestEpisode.Position);

        // Act
        var response = await Client.PostAsJsonAsync(_baseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseDto = await ReadFromJsonAsync<EpisodeDto>(response);
        responseDto.Should().NotBeNull();
        responseDto.TitleId.Should().Be(request.TitleId);
        responseDto.Provider.Should().Be(request.Provider);
        responseDto.Title.Should().Be(request.Title);
        responseDto.Overview.Should().Be(request.Overview);
        responseDto.Position.Should().Be(request.Position);

        var responseDb = await Context.Episodes
            .SingleAsync(x => x.Id == new EpisodeId(responseDto.Id));

        responseDb.Should().NotBeNull();
        EpisodeAssertions.AssertEpisode(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldNotCreateEpisodeBecauseUnauthorized()
    {
        // Arrange
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        var request = new CreateEpisodeDto(
            TitleId: _secondTestEpisode.TitleId.Value,
            Provider: _secondTestEpisode.Provider,
            ExternalId: _secondTestEpisode.ExternalId,
            Title: _secondTestEpisode.OriginalTitle,
            Overview: _secondTestEpisode.Overview,
            Position: _secondTestEpisode.Position);

        // Act
        var response = await unauthorizedClient.PostAsJsonAsync(_baseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var responseDb = await Context.Episodes
            .SingleOrDefaultAsync(x => x.OriginalTitle == request.Title);

        responseDb.Should().BeNull();
    }
    
    [Fact]
    public async Task ShouldNotCreateEpisodeBecauseForbidden()
    {
        // Arrange
        Client.DefaultRequestHeaders.Remove("X-Test-Clerk-Id");
        Client.DefaultRequestHeaders.Add("X-Test-Clerk-Id", _regularUser.ClerkId);
        
        var request = new CreateEpisodeDto(
            TitleId: _secondTestEpisode.TitleId.Value,
            Provider: _secondTestEpisode.Provider,
            ExternalId: _secondTestEpisode.ExternalId,
            Title: _secondTestEpisode.OriginalTitle,
            Overview: _secondTestEpisode.Overview,
            Position: _secondTestEpisode.Position);

        // Act
        var response = await Client.PostAsJsonAsync(_baseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        var responseDb = await Context.Episodes
            .SingleOrDefaultAsync(x => x.OriginalTitle == request.Title);

        responseDb.Should().BeNull();
    }
    
    [Fact]
    public async Task ShouldNotCreateEpisodeBecauseTitleAlreadyExists()
    {
        // Arrange
        var request = new CreateEpisodeDto(
            TitleId: _secondTestEpisode.TitleId.Value,
            Provider: _firstTestEpisode.Provider,
            ExternalId: _firstTestEpisode.ExternalId,
            Title: _secondTestEpisode.OriginalTitle,
            Overview: _secondTestEpisode.Overview,
            Position: _secondTestEpisode.Position);

        // Act
        var response = await Client.PostAsJsonAsync(_baseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var responseDb = await Context.Episodes
            .SingleAsync(x => x.Provider == request.Provider && x.ExternalId == request.ExternalId);

        responseDb.Should().NotBeNull();
    }
    
    [Fact]
    public async Task ShouldNotCreateEpisodeBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new CreateEpisodeDto(
            TitleId: _secondTestEpisode.TitleId.Value,
            Provider: _secondTestEpisode.Provider,
            ExternalId: _secondTestEpisode.ExternalId,
            Title: "",
            Overview: null,
            Position: _secondTestEpisode.Position);

        // Act
        var response = await Client.PostAsJsonAsync(_baseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var responseDb = await Context.Episodes
            .SingleOrDefaultAsync(x => x.OriginalTitle == request.Title);

        responseDb.Should().BeNull();
    }
    
    [Fact]
    public async Task ShouldUpdateEpisode()
    {
        // Arrange
        var request = new UpdateEpisodeDto(
            Provider: _secondTestEpisode.Provider,
            ExternalId: _secondTestEpisode.ExternalId,
            Title: _secondTestEpisode.OriginalTitle,
            Overview: _secondTestEpisode.Overview,
            Position: _secondTestEpisode.Position,
            Attributes: null);

        // Act
        var response = await Client.PutAsJsonAsync($"{_baseRoute}/{_firstTestEpisode.Id}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseDto = await ReadFromJsonAsync<EpisodeDto>(response);
        responseDto.Should().NotBeNull();
        responseDto.TitleId.Should().Be(_firstTestTitle.Id.Value);
        responseDto.Provider.Should().Be(request.Provider);
        responseDto.ExternalId.Should().Be(request.ExternalId);
        responseDto.Title.Should().Be(request.Title);
        responseDto.Overview.Should().Be(request.Overview);
        responseDto.Position.Should().Be(request.Position);

        var responseDb = await Context.Episodes
            .SingleAsync(x => x.Id == new EpisodeId(responseDto.Id));

        responseDb.Should().NotBeNull();
        EpisodeAssertions.AssertEpisode(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldNotUpdateEpisodeBecauseUnauthorized()
    {
        // Arrange
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        var request = new UpdateEpisodeDto(
            Provider: _secondTestEpisode.Provider,
            ExternalId: _secondTestEpisode.ExternalId,
            Title: _secondTestEpisode.OriginalTitle,
            Overview: _secondTestEpisode.Overview,
            Position: _secondTestEpisode.Position,
            Attributes: null);

        // Act
        var response = await unauthorizedClient.PutAsJsonAsync($"{_baseRoute}/{_firstTestEpisode.Id}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var responseDb = await Context.Episodes
            .SingleOrDefaultAsync(x => x.OriginalTitle == request.Title);

        responseDb.Should().BeNull();
    }
    
    [Fact]
    public async Task ShouldNotUpdateEpisodeBecauseForbidden()
    {
        // Arrange
        Client.DefaultRequestHeaders.Remove("X-Test-Clerk-Id");
        Client.DefaultRequestHeaders.Add("X-Test-Clerk-Id", _regularUser.ClerkId);
        
        var request = new UpdateEpisodeDto(
            Provider: _secondTestEpisode.Provider,
            ExternalId: _secondTestEpisode.ExternalId,
            Title: _secondTestEpisode.OriginalTitle,
            Overview: _secondTestEpisode.Overview,
            Position: _secondTestEpisode.Position,
            Attributes: null);

        // Act
        var response = await Client.PutAsJsonAsync($"{_baseRoute}/{_firstTestEpisode.Id}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        var responseDb = await Context.Episodes
            .SingleOrDefaultAsync(x => x.OriginalTitle == request.Title);

        responseDb.Should().BeNull();
    }
    
    [Fact]
    public async Task ShouldNotUpdateEpisodeBecauseTitleAlreadyExists()
    {
        // Arrange
        await SeedSecondEpisode();
        var request = new UpdateEpisodeDto(
            Provider: _secondTestEpisode.Provider,
            ExternalId: _secondTestEpisode.ExternalId,
            Title: _secondTestEpisode.OriginalTitle,
            Overview: _secondTestEpisode.Overview,
            Position: _secondTestEpisode.Position,
            Attributes: null);

        // Act
        var response = await Client.PutAsJsonAsync($"{_baseRoute}/{_firstTestEpisode.Id}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var responseDb = await Context.Episodes
            .SingleAsync(x => x.Provider == request.Provider && x.ExternalId == request.ExternalId);

        responseDb.Should().NotBeNull();
    }
    
    [Fact]
    public async Task ShouldNotUpdateEpisodeBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new UpdateEpisodeDto(
            Provider: _secondTestEpisode.Provider,
            ExternalId: _secondTestEpisode.ExternalId,
            Title: _secondTestEpisode.OriginalTitle,
            Overview: null,
            Position: -4,
            Attributes: null);

        // Act
        var response = await Client.PutAsJsonAsync($"{_baseRoute}/{_firstTestEpisode.Id}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var responseDb = await Context.Episodes
            .SingleOrDefaultAsync(x => x.OriginalTitle == request.Title);

        responseDb.Should().BeNull();
    }
    
    [Fact]
    public async Task ShouldDeleteTitle()
    {
        // Arrange
        var episodeId = _firstTestEpisode.Id;
        
        // Act
        var response = await Client.DeleteAsync($"{_baseRoute}/{episodeId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var responseDb = await Context.Episodes
            .SingleOrDefaultAsync(x => x.Id == episodeId);

        responseDb.Should().BeNull();
    }
    
    [Fact]
    public async Task ShouldNotDeleteTitleBecauseUnauthorized()
    {
        // Arrange
        var episodeId = _firstTestEpisode.Id;
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await unauthorizedClient.DeleteAsync($"{_baseRoute}/{episodeId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var responseDb = await Context.Episodes
            .SingleOrDefaultAsync(x => x.Id == episodeId);

        responseDb.Should().NotBeNull();
    }
    
    [Fact]
    public async Task ShouldNotDeleteTitleBecauseForbidden()
    {
        // Arrange
        var episodeId = _firstTestEpisode.Id;
        Client.DefaultRequestHeaders.Remove("X-Test-Clerk-Id");
        Client.DefaultRequestHeaders.Add("X-Test-Clerk-Id", _regularUser.ClerkId);

        // Act
        var response = await Client.DeleteAsync($"{_baseRoute}/{episodeId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        var responseDb = await Context.Episodes
            .SingleOrDefaultAsync(x => x.Id == episodeId);
        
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
        var episode = await Context.Episodes.FirstAsync(x => x.Id == _firstTestEpisode.Id);
        episode.Update(
            episode.Provider,
            episode.ExternalId,
            episode.OriginalTitle,
            episode.Overview,
            episode.Position,
            DateTime.UtcNow.AddHours(-5),
            episode.Attributes);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        // Act
        var response = await Client.PostAsync($"{_baseRoute}/{episode.Id}/refresh", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseDto = await ReadFromJsonAsync<EpisodeDto>(response);
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));

        var responseDb = await Context.Episodes
            .SingleAsync(x => x.Id == new EpisodeId(responseDto.Id));

        responseDb.Should().NotBeNull();
        EpisodeAssertions.AssertEpisode(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldNotRefreshTitleBecauseUnauthorized()
    {
        // Arrange
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        var episode = await Context.Episodes.FirstAsync(x => x.Id == _firstTestEpisode.Id);
        episode.Update(
            episode.Provider,
            episode.ExternalId,
            episode.OriginalTitle,
            episode.Overview,
            episode.Position,
            DateTime.UtcNow.AddHours(-5),
            episode.Attributes);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        // Act
        var response = await unauthorizedClient.PostAsync($"{_baseRoute}/{episode.Id}/refresh", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var responseDb = await Context.Episodes
            .SingleOrDefaultAsync(x => x.Id == episode.Id);

        responseDb.Should().NotBeNull();
        responseDb.FetchedAt.Should().NotBeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }
    
    [Fact]
    public async Task ShouldNotRefreshTitleBecauseForbidden()
    {
        // Arrange
        var episode = await Context.Episodes.FirstAsync(x => x.Id == _firstTestEpisode.Id);
        episode.Update(
            episode.Provider,
            episode.ExternalId,
            episode.OriginalTitle,
            episode.Overview,
            episode.Position,
            DateTime.UtcNow.AddHours(-5),
            episode.Attributes);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
        
        Client.DefaultRequestHeaders.Remove("X-Test-Clerk-Id");
        Client.DefaultRequestHeaders.Add("X-Test-Clerk-Id", _regularUser.ClerkId);

        // Act
        var response = await Client.PostAsync($"{_baseRoute}/{episode.Id}/refresh", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        var responseDb = await Context.Episodes
            .SingleOrDefaultAsync(x => x.Id == episode.Id);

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