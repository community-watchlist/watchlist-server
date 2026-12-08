using System.Net;
using System.Net.Http.Json;
using Api.Dtos.Episodes;
using Domain.Episodes;
using Domain.Titles;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Titles;
using Xunit;

namespace Api.Tests.Integration.Titles;

public class EpisodeAnimeTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly Title _firstTestAnime;
    private readonly Episode _firstTestEpisodeOfFirstAnime;
    private readonly Episode _secondTestEpisodeOfFirstAnime;
    
    private readonly Title _secondTestAnime;
    private readonly Episode _firstTestEpisodeOfSecondAnime;
    private readonly Episode _secondTestEpisodeOfSecondAnime;
    
    private readonly Title _firstTestMovie;

    private readonly string _animeBaseRoute;
    private readonly string _animeEpisodesByIdBaseRoute;
    
    public EpisodeAnimeTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstTestAnime = AnimeTitlesTestData.FirstTestAnime();
        _secondTestAnime = AnimeTitlesTestData.SecondTestAnime();
        _firstTestEpisodeOfFirstAnime = AnimeEpisodesTestData.FirstTestEpisodeOfFirstAnime(_firstTestAnime.Id);
        _secondTestEpisodeOfFirstAnime = AnimeEpisodesTestData.SecondTestEpisodeOfFirstAnime(_firstTestAnime.Id);
        _firstTestEpisodeOfSecondAnime = AnimeEpisodesTestData.FirstTestEpisodeOfSecondAnime(_secondTestAnime.Id);
        _secondTestEpisodeOfSecondAnime = AnimeEpisodesTestData.SecondTestEpisodeOfSecondAnime(_secondTestAnime.Id);
        _firstTestMovie = MovieTitlesTestData.FirstTestMovie();

        _animeBaseRoute = $"titles/anime";
        _animeEpisodesByIdBaseRoute = $"{_animeBaseRoute}/{_firstTestAnime.Id}/episodes";
    }
    
    public async Task InitializeAsync()
    {
        await Context.Titles.AddRangeAsync(_firstTestMovie, _firstTestAnime);
        await Context.Episodes.AddRangeAsync(_firstTestEpisodeOfFirstAnime);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Titles.RemoveRange(Context.Titles.IgnoreQueryFilters());
        Context.Episodes.RemoveRange(Context.Episodes.IgnoreQueryFilters());
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    private async Task SeedSecondEpisodeForFirstAnime()
    {
        await Context.Episodes.AddAsync(_secondTestEpisodeOfFirstAnime);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
    
    private async Task SeedSecondAnimeWithEpisodes()
    {
        await Context.Titles.AddAsync(_secondTestAnime);
        await Context.Episodes.AddRangeAsync(_firstTestEpisodeOfSecondAnime, _secondTestEpisodeOfSecondAnime);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
    
    [Fact]
    public async Task ShouldGetEpisodeById()
    {
        // Arrange
        await SeedSecondEpisodeForFirstAnime();
        
        // Act
        var response = await Client.GetAsync($"{_animeBaseRoute}/episodes/{_firstTestEpisodeOfFirstAnime.Id}");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseDto = await response.Content.ReadFromJsonAsync<EpisodeDto>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Episodes
            .FirstOrDefaultAsync(x => x.Id == _firstTestEpisodeOfFirstAnime.Id);
        
        responseDb.Should().NotBeNull();
        EpisodeAssertions.AssertEpisode(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetEpisodeByIdUnauthorized()
    {
        // Arrange
        await SeedSecondEpisodeForFirstAnime();
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        
        // Act
        var response = await unauthorizedClient.GetAsync($"{_animeBaseRoute}/episodes/{_firstTestEpisodeOfFirstAnime.Id}");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseDto = await response.Content.ReadFromJsonAsync<EpisodeDto>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Episodes
            .FirstOrDefaultAsync(x => x.Id == _firstTestEpisodeOfFirstAnime.Id);
        
        responseDb.Should().NotBeNull();
        EpisodeAssertions.AssertEpisode(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetEpisodeByIdAndUpdateStale()
    {
        // Arrange
        var episode = await Context.Episodes.FirstAsync(x => x.Id == _firstTestEpisodeOfFirstAnime.Id);
        episode.Update(
            episode.Provider,
            episode.ExternalId,
            episode.OriginalTitle,
            episode.Overview,
            episode.Position,
            DateTime.UtcNow.AddDays(-3),
            episode.Attributes);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
        
        // Act
        var response = await Client.GetAsync($"{_animeBaseRoute}/episodes/{_firstTestEpisodeOfFirstAnime.Id}");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseDto = await response.Content.ReadFromJsonAsync<EpisodeDto>();
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Episodes
            .FirstOrDefaultAsync(x => x.Id == _firstTestEpisodeOfFirstAnime.Id);
        
        responseDb.Should().NotBeNull();
        EpisodeAssertions.AssertEpisode(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetEpisodeByIdAndNotUpdateFresh()
    {
        // Arrange
        var episode = await Context.Episodes.FirstAsync(x => x.Id == _firstTestEpisodeOfFirstAnime.Id);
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
        var response = await Client.GetAsync($"{_animeBaseRoute}/episodes/{_firstTestEpisodeOfFirstAnime.Id}");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseDto = await response.Content.ReadFromJsonAsync<EpisodeDto>();
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().NotBeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Episodes
            .FirstOrDefaultAsync(x => x.Id == _firstTestEpisodeOfFirstAnime.Id);
        
        responseDb.Should().NotBeNull();
        EpisodeAssertions.AssertEpisode(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldNotGetEpisodeByIdBecauseNotFound()
    {
        // Act
        var response = await Client.GetAsync($"{_animeBaseRoute}/episodes/{Guid.NewGuid()}");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    
    [Fact]
    public async Task ShouldGetAllEpisodesByAnimeId()
    {
        // Arrange
        await SeedSecondEpisodeForFirstAnime();
        await SeedSecondAnimeWithEpisodes();
        
        // Act
        var response = await Client.GetAsync(_animeEpisodesByIdBaseRoute);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<EpisodeShortDto>>();
        responseDto.Should().NotBeNull();

        var responseDb = await Context.Episodes
            .Where(x => x.TitleId == _firstTestAnime.Id)
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        responseDb.Should().HaveCount(responseDto.Count);
        foreach (var item in responseDto)
        {
            EpisodeAssertions.AssertEpisode(responseDb, item);
        }
    }
    
    [Fact]
    public async Task ShouldGetAllEpisodesByAnimeIdUnauthorized()
    {
        // Arrange
        await SeedSecondEpisodeForFirstAnime();
        await SeedSecondAnimeWithEpisodes();
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        
        // Act
        var response = await unauthorizedClient.GetAsync(_animeEpisodesByIdBaseRoute);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<EpisodeShortDto>>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Episodes
            .Where(x => x.TitleId == _firstTestAnime.Id)
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        responseDb.Should().HaveCount(responseDto.Count);
        foreach (var item in responseDto)
        {
            EpisodeAssertions.AssertEpisode(responseDb, item);
        }
    }
    
    [Fact]
    public async Task ShouldGetAllEpisodesByAnimeIdAndUpdateStale()
    {
        // Arrange
        var episode = await Context.Episodes.FirstAsync(x => x.Id == _firstTestEpisodeOfFirstAnime.Id);
        episode.Update(
            episode.Provider,
            episode.ExternalId,
            episode.OriginalTitle,
            episode.Overview,
            episode.Position,
            DateTime.UtcNow.AddDays(-3),
            episode.Attributes);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
        await SeedSecondEpisodeForFirstAnime();
        await SeedSecondAnimeWithEpisodes();
        
        // Act
        var response = await Client.GetAsync(_animeEpisodesByIdBaseRoute);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<EpisodeShortDto>>();
        responseDto.Should().NotBeNull();
        responseDto.First(x => x.Id == episode.Id.Value).FetchedAt
            .Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));

        var responseDb = await Context.Episodes
            .Where(x => x.TitleId == _firstTestAnime.Id)
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        responseDb.Should().HaveCount(responseDto.Count);
        foreach (var item in responseDto)
        {
            EpisodeAssertions.AssertEpisode(responseDb, item);
        }
    }
    
    [Fact]
    public async Task ShouldGetAllEpisodesByAnimeIdAndNotUpdateFresh()
    {
        // Arrange
        var episode = await Context.Episodes.FirstAsync(x => x.Id == _firstTestEpisodeOfFirstAnime.Id);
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
        await SeedSecondEpisodeForFirstAnime();
        await SeedSecondAnimeWithEpisodes();
        
        // Act
        var response = await Client.GetAsync(_animeEpisodesByIdBaseRoute);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<EpisodeShortDto>>();
        responseDto.Should().NotBeNull();
        responseDto.First(x => x.Id == episode.Id.Value).FetchedAt
            .Should().NotBeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Episodes
            .Where(x => x.TitleId == _firstTestAnime.Id)
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        responseDb.Should().HaveCount(responseDto.Count);
        foreach (var item in responseDto)
        {
            EpisodeAssertions.AssertEpisode(responseDb, item);
        }
    }
    
    [Fact]
    public async Task ShouldNotGetAllEpisodesByAnimeIdBecauseNotFound()
    {
        // Act
        var response = await Client.GetAsync($"{_animeBaseRoute}/{Guid.NewGuid()}/episodes");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    
    [Fact]
    public async Task ShouldGetEpisodeByAnimeIdAndPosition()
    {
        // Arrange
        await SeedSecondEpisodeForFirstAnime();
        
        // Act
        var response = await Client.GetAsync($"{_animeEpisodesByIdBaseRoute}/1");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseDto = await response.Content.ReadFromJsonAsync<EpisodeDto>();
        responseDto.Should().NotBeNull();

        var responseDb = await Context.Episodes.FirstOrDefaultAsync(x => x.TitleId == _firstTestAnime.Id);
        
        responseDb.Should().NotBeNull();
        EpisodeAssertions.AssertEpisode(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetEpisodeByAnimeIdAndPositionUnauthorized()
    {
        // Arrange
        await SeedSecondEpisodeForFirstAnime();
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        
        // Act
        var response = await unauthorizedClient.GetAsync($"{_animeEpisodesByIdBaseRoute}/1");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseDto = await response.Content.ReadFromJsonAsync<EpisodeDto>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Episodes.FirstOrDefaultAsync(x => x.TitleId == _firstTestAnime.Id);
        
        responseDb.Should().NotBeNull();
        EpisodeAssertions.AssertEpisode(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetEpisodeByAnimeIdAndPositionAndUpdateStale()
    {
        // Arrange
        var episode = await Context.Episodes.FirstAsync(x => x.Id == _firstTestEpisodeOfFirstAnime.Id);
        episode.Update(
            episode.Provider,
            episode.ExternalId,
            episode.OriginalTitle,
            episode.Overview,
            episode.Position,
            DateTime.UtcNow.AddDays(-3),
            episode.Attributes);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
        await SeedSecondEpisodeForFirstAnime();
        
        // Act
        var response = await Client.GetAsync($"{_animeEpisodesByIdBaseRoute}/1");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseDto = await response.Content.ReadFromJsonAsync<EpisodeDto>();
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));

        var responseDb = await Context.Episodes.FirstOrDefaultAsync(x => x.TitleId == _firstTestAnime.Id);
        
        responseDb.Should().NotBeNull();
        EpisodeAssertions.AssertEpisode(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetEpisodeByAnimeIdAndPositionAndNotUpdateFresh()
    {
        // Arrange
        var episode = await Context.Episodes.FirstAsync(x => x.Id == _firstTestEpisodeOfFirstAnime.Id);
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
        await SeedSecondEpisodeForFirstAnime();
        
        // Act
        var response = await Client.GetAsync($"{_animeEpisodesByIdBaseRoute}/1");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseDto = await response.Content.ReadFromJsonAsync<EpisodeDto>();
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().NotBeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Episodes
            .FirstOrDefaultAsync(x => x.TitleId == _firstTestAnime.Id);
        
        responseDb.Should().NotBeNull();
        EpisodeAssertions.AssertEpisode(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldNotGetEpisodeByAnimeIdAndPositionBecauseNotFound()
    {
        // Act
        var response = await Client.GetAsync($"{_animeEpisodesByIdBaseRoute}/54");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.ServiceUnavailable);
    }
}