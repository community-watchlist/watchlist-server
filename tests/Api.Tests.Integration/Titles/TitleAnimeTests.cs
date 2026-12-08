using System.Net;
using System.Net.Http.Json;
using Api.Dtos.Titles;
using Domain.Titles;
using Domain.Titles.Attributes;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Titles;
using Xunit;

namespace Api.Tests.Integration.Titles;

public class TitleAnimeTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly TitleType _baseType;
    private readonly Title _firstTestAnime;
    private readonly Title _secondTestAnime;
    private readonly Title _firstTestMovie;

    private readonly string _animeBaseRoute;
    private readonly string _animeByIdRoute;
    
    public TitleAnimeTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _baseType = TitleType.Anime;
        _firstTestAnime = AnimeTitlesTestData.FirstTestAnime();
        _secondTestAnime = AnimeTitlesTestData.SecondTestAnime();
        _firstTestMovie = MovieTitlesTestData.FirstTestMovie();

        _animeBaseRoute = "titles/anime";
        _animeByIdRoute = $"{_animeBaseRoute}/{_firstTestAnime.Id}";
    }
    
    public async Task InitializeAsync()
    {
        await Context.Titles.AddRangeAsync(_firstTestAnime, _firstTestMovie);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Titles.RemoveRange(Context.Titles.IgnoreQueryFilters());
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    private async Task SeedSecondAnime()
    {
        await Context.Titles.AddAsync(_secondTestAnime);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    [Fact]
    public async Task ShouldGetAllAnime()
    {
        // Arrange
        await SeedSecondAnime();
        
        // Act
        var response = await Client.GetAsync(_animeBaseRoute);
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Where(x => x.Type.Equals(_baseType))
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        responseDb.Count.Should().Be(responseDto.Count);
        foreach (var item in responseDb)
        {
            responseDto.Any(x => x.Id == item.Id.Value).Should().BeTrue();
            responseDto.Any(x => x.Type == item.Type.ToString()).Should().BeTrue();
            responseDto.Any(x => x.Provider == item.Provider).Should().BeTrue();
            responseDto.Any(x => x.Title == item.OriginalTitle).Should().BeTrue();
            responseDto.Any(x => x.Overview == item.Overview).Should().BeTrue();
            responseDto.Any(x => x.ReleaseStatus == item.TitleReleaseStatus.ToString()).Should().BeTrue();
            responseDto.Any(x => x.TitleRating == item.Attributes?.Rating.ToString()).Should().BeTrue();
            responseDto.Any(x => x.ExternalScore.Equals(item.Attributes?.ExternalScore)).Should().BeTrue();
            responseDto.Any(x => x.ExternalScoreCount == item.Attributes?.ExternalScoreCount).Should().BeTrue();
            responseDto.Any(x => x.ReleaseDate.Equals(item.Attributes?.ReleaseDate)).Should().BeTrue();
        }
    }
    
    [Fact]
    public async Task ShouldGetAllAnimeWhenUnauthorized()
    {
        // Arrange
        await SeedSecondAnime();
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        
        // Act
        var response = await unauthorizedClient.GetAsync(_animeBaseRoute);
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Where(x => x.Type.Equals(_baseType))
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        responseDb.Count.Should().Be(responseDto.Count);
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertTitle(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetAnime()
    {
        // Act
        var response = await Client.GetAsync(_animeByIdRoute);
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleDto>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestAnime.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertTitle(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetAnimeUnauthorized()
    {
        // Arrange
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        
        // Act
        var response = await unauthorizedClient.GetAsync(_animeByIdRoute);
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleDto>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestAnime.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertTitle(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetAnimeAndUpdateStale()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestAnime.Id);
        title.Update(
            title.Type,
            title.Provider,
            title.ExternalId,
            title.OriginalTitle,
            title.Overview,
            title.TitleReleaseStatus,
            DateTime.UtcNow.AddDays(-3),
            title.Attributes);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
        
        // Act
        var response = await Client.GetAsync(_animeByIdRoute);
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleDto>();
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestAnime.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertTitle(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetAnimeAndUpdateNotDetailed()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestAnime.Id);
        title.Update(
            title.Type,
            title.Provider,
            title.ExternalId,
            title.OriginalTitle,
            title.Overview,
            title.TitleReleaseStatus,
            DateTime.UtcNow.AddHours(-5),
            TitleAttributes.Empty());
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
        
        // Act
        var response = await Client.GetAsync(_animeByIdRoute);
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleDto>();
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestAnime.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertTitle(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetAnimeAndNotUpdateFresh()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestAnime.Id);
        title.Update(
            title.Type,
            title.Provider,
            title.ExternalId,
            title.OriginalTitle,
            title.Overview,
            title.TitleReleaseStatus,
            DateTime.UtcNow.AddHours(-5),
            title.Attributes);
        title.IsDetailed.Should().BeTrue();
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
        
        // Act
        var response = await Client.GetAsync(_animeByIdRoute);
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleDto>();
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().NotBeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestAnime.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertTitle(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldNotGetAnimeBecauseNotFound()
    {
        // Act
        var response = await Client.GetAsync($"{_animeBaseRoute}/{Guid.NewGuid()}");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    
    [Fact]
    public async Task ShouldGetAnimeDetails()
    {
        // Act
        var response = await Client.GetAsync($"{_animeByIdRoute}/details");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleDetailsDto>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestAnime.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertTitle(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetAnimeDetailsUnauthorized()
    {
        // Arrange
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        
        // Act
        var response = await unauthorizedClient.GetAsync($"{_animeByIdRoute}/details");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleDetailsDto>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestAnime.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertTitle(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetAnimeDetailsAndUpdateStale()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestAnime.Id);
        title.Update(
            title.Type,
            title.Provider,
            title.ExternalId,
            title.OriginalTitle,
            title.Overview,
            title.TitleReleaseStatus,
            DateTime.UtcNow.AddDays(-3),
            title.Attributes);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
        
        // Act
        var response = await Client.GetAsync($"{_animeByIdRoute}/details");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleDetailsDto>();
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestAnime.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertTitle(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetAnimeDetailsAndUpdateNotDetailed()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestAnime.Id);
        title.Update(
            title.Type,
            title.Provider,
            title.ExternalId,
            title.OriginalTitle,
            title.Overview,
            title.TitleReleaseStatus,
            DateTime.UtcNow.AddHours(-5),
            TitleAttributes.Empty());
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
        
        // Act
        var response = await Client.GetAsync($"{_animeByIdRoute}/details");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleDetailsDto>();
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestAnime.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertTitle(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetAnimeDetailsAndNotUpdateFresh()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestAnime.Id);
        title.Update(
            title.Type,
            title.Provider,
            title.ExternalId,
            title.OriginalTitle,
            title.Overview,
            title.TitleReleaseStatus,
            DateTime.UtcNow.AddHours(-5),
            title.Attributes);
        title.IsDetailed.Should().BeTrue();
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
        
        // Act
        var response = await Client.GetAsync($"{_animeByIdRoute}/details");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleDetailsDto>();
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().NotBeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestAnime.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertTitle(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldNotGetAnimeDetailsBecauseNotFound()
    {
        // Act
        var response = await Client.GetAsync($"{_animeBaseRoute}/{Guid.NewGuid()}/details");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    
    [Fact]
    public async Task ShouldGetAnimeLinks()
    {
        // Act
        var response = await Client.GetAsync($"{_animeByIdRoute}/links");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleLinksDto>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestAnime.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertTitle(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetAnimeLinksUnauthorized()
    {
        // Arrange
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        
        // Act
        var response = await unauthorizedClient.GetAsync($"{_animeByIdRoute}/links");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleLinksDto>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestAnime.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertTitle(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetAnimeLinksAndUpdateStale()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestAnime.Id);
        title.Update(
            title.Type,
            title.Provider,
            title.ExternalId,
            title.OriginalTitle,
            title.Overview,
            title.TitleReleaseStatus,
            DateTime.UtcNow.AddDays(-3),
            title.Attributes);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
        
        // Act
        var response = await Client.GetAsync($"{_animeByIdRoute}/links");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleLinksDto>();
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestAnime.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertTitle(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetAnimeLinksAndNotUpdateFresh()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestAnime.Id);
        title.Update(
            title.Type,
            title.Provider,
            title.ExternalId,
            title.OriginalTitle,
            title.Overview,
            title.TitleReleaseStatus,
            DateTime.UtcNow.AddHours(-5),
            title.Attributes);
        title.IsDetailed.Should().BeTrue();
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
        
        // Act
        var response = await Client.GetAsync($"{_animeByIdRoute}/links");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleLinksDto>();
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().NotBeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestAnime.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertTitle(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldNotGetAnimeLinksBecauseNotFound()
    {
        // Act
        var response = await Client.GetAsync($"{_animeBaseRoute}/{Guid.NewGuid()}/links");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    
    [Fact]
    public async Task ShouldGetAnimeRelations()
    {
        // Act
        var response = await Client.GetAsync($"{_animeByIdRoute}/relations");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleRelationsDto>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestAnime.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertTitle(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetAnimeRelationsUnauthorized()
    {
        // Arrange
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        
        // Act
        var response = await unauthorizedClient.GetAsync($"{_animeByIdRoute}/relations");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleRelationsDto>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestAnime.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertTitle(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetAnimeRelationsAndUpdateStale()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestAnime.Id);
        title.Update(
            title.Type,
            title.Provider,
            title.ExternalId,
            title.OriginalTitle,
            title.Overview,
            title.TitleReleaseStatus,
            DateTime.UtcNow.AddDays(-3),
            title.Attributes);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
        
        // Act
        var response = await Client.GetAsync($"{_animeByIdRoute}/relations");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleRelationsDto>();
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestAnime.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertTitle(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetAnimeRelationsAndNotUpdateFresh()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestAnime.Id);
        title.Update(
            title.Type,
            title.Provider,
            title.ExternalId,
            title.OriginalTitle,
            title.Overview,
            title.TitleReleaseStatus,
            DateTime.UtcNow.AddHours(-5),
            title.Attributes);
        title.IsDetailed.Should().BeTrue();
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
        
        // Act
        var response = await Client.GetAsync($"{_animeByIdRoute}/relations");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleRelationsDto>();
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().NotBeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestAnime.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertTitle(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldNotGetAnimeRelationsBecauseNotFound()
    {
        // Act
        var response = await Client.GetAsync($"{_animeBaseRoute}/{Guid.NewGuid()}/relations");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    
    [Fact]
    public async Task ShouldGetAnimeBySearch()
    {
        // Arrange
        await SeedSecondAnime();
        
        // Act
        var response = await Client.GetAsync($"{_animeBaseRoute}/search?query=query");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        
        // So the provider is hardcoded so we just validate whatever we have
        var responseDb = await Context.Titles
            .Where(x => x.Type.Equals(_baseType))
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertTitle(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetAnimeBySearchUnauthorized()
    {
        // Arrange
        await SeedSecondAnime();
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        
        // Act
        var response = await unauthorizedClient.GetAsync($"{_animeBaseRoute}/search?query=query");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Where(x => x.Type.Equals(_baseType))
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertTitle(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetAnimeBySearchAndUpdateStale()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestAnime.Id);
        title.Update(
            title.Type,
            title.Provider,
            title.ExternalId,
            title.OriginalTitle,
            title.Overview,
            title.TitleReleaseStatus,
            DateTime.UtcNow.AddDays(-3),
            title.Attributes);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
        
        // Act
        var response = await Client.GetAsync($"{_animeBaseRoute}/search?query=query");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        responseDto.First(x => x.Id == title.Id.Value).FetchedAt
            .Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Where(x => x.Type.Equals(_baseType))
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertTitle(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetAnimeBySearchAndNotUpdateFresh()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestAnime.Id);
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
        var response = await Client.GetAsync($"{_animeBaseRoute}/search?query=query");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        responseDto.First(x => x.Id == title.Id.Value).FetchedAt
            .Should().NotBeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Where(x => x.Type.Equals(_baseType))
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertTitle(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetPopularAnime()
    {
        // Arrange
        await SeedSecondAnime();
        
        // Act
        var response = await Client.GetAsync($"{_animeBaseRoute}/popular");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        
        // So the provider is hardcoded so we just validate whatever we have
        var responseDb = await Context.Titles
            .Where(x => x.Type.Equals(_baseType))
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertTitle(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetPopularAnimeUnauthorized()
    {
        // Arrange
        await SeedSecondAnime();
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        
        // Act
        var response = await unauthorizedClient.GetAsync($"{_animeBaseRoute}/popular");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Where(x => x.Type.Equals(_baseType))
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertTitle(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetPopularAnimeAndUpdateStale()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestAnime.Id);
        title.Update(
            title.Type,
            title.Provider,
            title.ExternalId,
            title.OriginalTitle,
            title.Overview,
            title.TitleReleaseStatus,
            DateTime.UtcNow.AddDays(-3),
            title.Attributes);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
        
        // Act
        var response = await Client.GetAsync($"{_animeBaseRoute}/popular");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        responseDto.First(x => x.Id == title.Id.Value).FetchedAt
            .Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Where(x => x.Type.Equals(_baseType))
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertTitle(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetPopularAnimeAndNotUpdateFresh()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestAnime.Id);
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
        var response = await Client.GetAsync($"{_animeBaseRoute}/popular");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        responseDto.First(x => x.Id == title.Id.Value).FetchedAt
            .Should().NotBeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Where(x => x.Type.Equals(_baseType))
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertTitle(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetTopRatedAnime()
    {
        // Arrange
        await SeedSecondAnime();
        
        // Act
        var response = await Client.GetAsync($"{_animeBaseRoute}/top-rated");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        
        // So the provider is hardcoded so we just validate whatever we have
        var responseDb = await Context.Titles
            .Where(x => x.Type.Equals(_baseType))
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertTitle(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetTopRatedAnimeUnauthorized()
    {
        // Arrange
        await SeedSecondAnime();
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        
        // Act
        var response = await unauthorizedClient.GetAsync($"{_animeBaseRoute}/top-rated");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Where(x => x.Type.Equals(_baseType))
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertTitle(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetTopRatedAnimeAndUpdateStale()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestAnime.Id);
        title.Update(
            title.Type,
            title.Provider,
            title.ExternalId,
            title.OriginalTitle,
            title.Overview,
            title.TitleReleaseStatus,
            DateTime.UtcNow.AddDays(-3),
            title.Attributes);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
        
        // Act
        var response = await Client.GetAsync($"{_animeBaseRoute}/top-rated");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        responseDto.First(x => x.Id == title.Id.Value).FetchedAt
            .Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Where(x => x.Type.Equals(_baseType))
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertTitle(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetTopRatedAnimeAndNotUpdateFresh()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestAnime.Id);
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
        var response = await Client.GetAsync($"{_animeBaseRoute}/top-rated");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        responseDto.First(x => x.Id == title.Id.Value).FetchedAt
            .Should().NotBeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Where(x => x.Type.Equals(_baseType))
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertTitle(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetUpcomingAnime()
    {
        // Arrange
        await SeedSecondAnime();
        
        // Act
        var response = await Client.GetAsync($"{_animeBaseRoute}/upcoming");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        
        // So the provider is hardcoded so we just validate whatever we have
        var responseDb = await Context.Titles
            .Where(x => x.Type.Equals(_baseType))
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertTitle(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetUpcomingAnimeUnauthorized()
    {
        // Arrange
        await SeedSecondAnime();
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        
        // Act
        var response = await unauthorizedClient.GetAsync($"{_animeBaseRoute}/upcoming");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Where(x => x.Type.Equals(_baseType))
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertTitle(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetUpcomingAnimeAndUpdateStale()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestAnime.Id);
        title.Update(
            title.Type,
            title.Provider,
            title.ExternalId,
            title.OriginalTitle,
            title.Overview,
            title.TitleReleaseStatus,
            DateTime.UtcNow.AddDays(-3),
            title.Attributes);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
        
        // Act
        var response = await Client.GetAsync($"{_animeBaseRoute}/upcoming");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        responseDto.First(x => x.Id == title.Id.Value).FetchedAt
            .Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Where(x => x.Type.Equals(_baseType))
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertTitle(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetUpcomingAnimeAndNotUpdateFresh()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestAnime.Id);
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
        var response = await Client.GetAsync($"{_animeBaseRoute}/upcoming");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        responseDto.First(x => x.Id == title.Id.Value).FetchedAt
            .Should().NotBeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Where(x => x.Type.Equals(_baseType))
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertTitle(item, responseDto);
        }
    }
}