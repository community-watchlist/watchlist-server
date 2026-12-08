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

public class TitleMoviesTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly TitleType _baseType;
    private readonly Title _firstTestMovie;
    private readonly Title _secondTestMovie;
    private readonly Title _firstTestAnime;

    private readonly string _moviesBaseRoute;
    private readonly string _movieByIdRoute;
    
    public TitleMoviesTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _baseType = TitleType.Movie;
        _firstTestMovie = MovieTitlesTestData.FirstTestMovie();
        _secondTestMovie = MovieTitlesTestData.SecondTestMovie();
        _firstTestAnime = AnimeTitlesTestData.FirstTestAnime();

        _moviesBaseRoute = "titles/movie";
        _movieByIdRoute = $"{_moviesBaseRoute}/{_firstTestMovie.Id}";
    }
    
    public async Task InitializeAsync()
    {
        await Context.Titles.AddRangeAsync(_firstTestMovie, _firstTestAnime);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Titles.RemoveRange(Context.Titles.IgnoreQueryFilters());
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    private async Task SeedSecondMovie()
    {
        await Context.Titles.AddAsync(_secondTestMovie);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    [Fact]
    public async Task ShouldGetAllMovies()
    {
        // Arrange
        await SeedSecondMovie();
        
        // Act
        var response = await Client.GetAsync(_moviesBaseRoute);
        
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
    public async Task ShouldGetAllMoviesWhenUnauthorized()
    {
        // Arrange
        await SeedSecondMovie();
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        
        // Act
        var response = await unauthorizedClient.GetAsync(_moviesBaseRoute);
        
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
            TitleAssertions.AssertMovie(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetMovie()
    {
        // Act
        var response = await Client.GetAsync(_movieByIdRoute);
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleDto>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestMovie.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertMovie(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetMovieUnauthorized()
    {
        // Arrange
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        
        // Act
        var response = await unauthorizedClient.GetAsync(_movieByIdRoute);
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleDto>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestMovie.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertMovie(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetMovieAndUpdateStale()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestMovie.Id);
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
        var response = await Client.GetAsync(_movieByIdRoute);
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleDto>();
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestMovie.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertMovie(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetMovieAndUpdateNotDetailed()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestMovie.Id);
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
        var response = await Client.GetAsync(_movieByIdRoute);
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleDto>();
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestMovie.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertMovie(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetMovieAndNotUpdateFresh()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestMovie.Id);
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
        var response = await Client.GetAsync(_movieByIdRoute);
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleDto>();
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().NotBeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestMovie.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertMovie(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldNotGetMovieBecauseNotFound()
    {
        // Act
        var response = await Client.GetAsync($"{_moviesBaseRoute}/{Guid.NewGuid()}");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    
    [Fact]
    public async Task ShouldGetMovieDetails()
    {
        // Act
        var response = await Client.GetAsync($"{_movieByIdRoute}/details");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleDetailsDto>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestMovie.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertMovie(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetMovieDetailsUnauthorized()
    {
        // Arrange
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        
        // Act
        var response = await unauthorizedClient.GetAsync($"{_movieByIdRoute}/details");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleDetailsDto>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestMovie.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertMovie(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetMovieDetailsAndUpdateStale()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestMovie.Id);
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
        var response = await Client.GetAsync($"{_movieByIdRoute}/details");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleDetailsDto>();
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestMovie.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertMovie(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetMovieDetailsAndUpdateNotDetailed()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestMovie.Id);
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
        var response = await Client.GetAsync($"{_movieByIdRoute}/details");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleDto>();
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestMovie.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertMovie(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetMovieDetailsAndNotUpdateFresh()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestMovie.Id);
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
        var response = await Client.GetAsync($"{_movieByIdRoute}/details");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleDetailsDto>();
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().NotBeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestMovie.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertMovie(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldNotGetMovieDetailsBecauseNotFound()
    {
        // Act
        var response = await Client.GetAsync($"{_moviesBaseRoute}/{Guid.NewGuid()}/details");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    
    [Fact]
    public async Task ShouldGetMovieLinks()
    {
        // Act
        var response = await Client.GetAsync($"{_movieByIdRoute}/links");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleLinksDto>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestMovie.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertMovie(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetMovieLinksUnauthorized()
    {
        // Arrange
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        
        // Act
        var response = await unauthorizedClient.GetAsync($"{_movieByIdRoute}/links");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleLinksDto>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestMovie.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertMovie(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetMovieLinksAndUpdateStale()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestMovie.Id);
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
        var response = await Client.GetAsync($"{_movieByIdRoute}/links");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleLinksDto>();
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestMovie.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertMovie(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetMovieLinksAndNotUpdateFresh()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestMovie.Id);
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
        var response = await Client.GetAsync($"{_movieByIdRoute}/links");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleLinksDto>();
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().NotBeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestMovie.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertMovie(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldNotGetMovieLinksBecauseNotFound()
    {
        // Act
        var response = await Client.GetAsync($"{_moviesBaseRoute}/{Guid.NewGuid()}/links");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    
    [Fact]
    public async Task ShouldGetMovieRelations()
    {
        // Act
        var response = await Client.GetAsync($"{_movieByIdRoute}/relations");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleRelationsDto>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestMovie.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertMovie(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetMovieRelationsUnauthorized()
    {
        // Arrange
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        
        // Act
        var response = await unauthorizedClient.GetAsync($"{_movieByIdRoute}/relations");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleRelationsDto>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestMovie.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertMovie(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetMovieRelationsAndUpdateStale()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestMovie.Id);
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
        var response = await Client.GetAsync($"{_movieByIdRoute}/relations");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleRelationsDto>();
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestMovie.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertMovie(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetMovieRelationsAndNotUpdateFresh()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestMovie.Id);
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
        var response = await Client.GetAsync($"{_movieByIdRoute}/relations");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleRelationsDto>();
        responseDto.Should().NotBeNull();
        responseDto.FetchedAt.Should().NotBeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Include(x => x.Poster)
            .FirstOrDefaultAsync(x => x.Id == _firstTestMovie.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertMovie(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldNotGetMovieRelationsBecauseNotFound()
    {
        // Act
        var response = await Client.GetAsync($"{_moviesBaseRoute}/{Guid.NewGuid()}/relations");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    
    [Fact]
    public async Task ShouldGetMoviesBySearch()
    {
        // Arrange
        await SeedSecondMovie();
        
        // Act
        var response = await Client.GetAsync($"{_moviesBaseRoute}/search?query=query");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        
        // So the provider is hardcoded so we just validate whatever we have
        var responseDb = await Context.Titles
            .Where(x => x.Type == TitleType.Movie)
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertMovie(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetMoviesBySearchUnauthorized()
    {
        // Arrange
        await SeedSecondMovie();
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        
        // Act
        var response = await unauthorizedClient.GetAsync($"{_moviesBaseRoute}/search?query=query");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Where(x => x.Type == TitleType.Movie)
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertMovie(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetMoviesBySearchAndUpdateStale()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestMovie.Id);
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
        var response = await Client.GetAsync($"{_moviesBaseRoute}/search?query=query");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        responseDto.First(x => x.Id == title.Id.Value).FetchedAt
            .Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Where(x => x.Type == TitleType.Movie)
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertMovie(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetMoviesBySearchAndNotUpdateFresh()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestMovie.Id);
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
        var response = await Client.GetAsync($"{_moviesBaseRoute}/search?query=query");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        responseDto.First(x => x.Id == title.Id.Value).FetchedAt
            .Should().NotBeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Where(x => x.Type == TitleType.Movie)
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertMovie(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetPopularMovies()
    {
        // Arrange
        await SeedSecondMovie();
        
        // Act
        var response = await Client.GetAsync($"{_moviesBaseRoute}/popular");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        
        // So the provider is hardcoded so we just validate whatever we have
        var responseDb = await Context.Titles
            .Where(x => x.Type == TitleType.Movie)
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertMovie(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetPopularMoviesUnauthorized()
    {
        // Arrange
        await SeedSecondMovie();
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        
        // Act
        var response = await unauthorizedClient.GetAsync($"{_moviesBaseRoute}/popular");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Where(x => x.Type == TitleType.Movie)
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertMovie(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetPopularMoviesAndUpdateStale()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestMovie.Id);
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
        var response = await Client.GetAsync($"{_moviesBaseRoute}/popular");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        responseDto.First(x => x.Id == title.Id.Value).FetchedAt
            .Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Where(x => x.Type == TitleType.Movie)
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertMovie(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetPopularMoviesAndNotUpdateFresh()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestMovie.Id);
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
        var response = await Client.GetAsync($"{_moviesBaseRoute}/popular");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        responseDto.First(x => x.Id == title.Id.Value).FetchedAt
            .Should().NotBeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Where(x => x.Type == TitleType.Movie)
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertMovie(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetTopRatedMovies()
    {
        // Arrange
        await SeedSecondMovie();
        
        // Act
        var response = await Client.GetAsync($"{_moviesBaseRoute}/top-rated");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        
        // So the provider is hardcoded so we just validate whatever we have
        var responseDb = await Context.Titles
            .Where(x => x.Type == TitleType.Movie)
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertMovie(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetTopRatedMoviesUnauthorized()
    {
        // Arrange
        await SeedSecondMovie();
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        
        // Act
        var response = await unauthorizedClient.GetAsync($"{_moviesBaseRoute}/top-rated");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Where(x => x.Type == TitleType.Movie)
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertMovie(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetTopRatedMoviesAndUpdateStale()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestMovie.Id);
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
        var response = await Client.GetAsync($"{_moviesBaseRoute}/top-rated");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        responseDto.First(x => x.Id == title.Id.Value).FetchedAt
            .Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Where(x => x.Type == TitleType.Movie)
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertMovie(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetTopRatedMoviesAndNotUpdateFresh()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestMovie.Id);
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
        var response = await Client.GetAsync($"{_moviesBaseRoute}/top-rated");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        responseDto.First(x => x.Id == title.Id.Value).FetchedAt
            .Should().NotBeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Where(x => x.Type == TitleType.Movie)
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertMovie(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetUpcomingMovies()
    {
        // Arrange
        await SeedSecondMovie();
        
        // Act
        var response = await Client.GetAsync($"{_moviesBaseRoute}/upcoming");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        
        // So the provider is hardcoded so we just validate whatever we have
        var responseDb = await Context.Titles
            .Where(x => x.Type == TitleType.Movie)
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertMovie(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetUpcomingMoviesUnauthorized()
    {
        // Arrange
        await SeedSecondMovie();
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        
        // Act
        var response = await unauthorizedClient.GetAsync($"{_moviesBaseRoute}/upcoming");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Where(x => x.Type == TitleType.Movie)
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertMovie(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetUpcomingMoviesAndUpdateStale()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestMovie.Id);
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
        var response = await Client.GetAsync($"{_moviesBaseRoute}/upcoming");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        responseDto.First(x => x.Id == title.Id.Value).FetchedAt
            .Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Where(x => x.Type == TitleType.Movie)
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertMovie(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetUpcomingMoviesAndNotUpdateFresh()
    {
        // Arrange
        var title = await Context.Titles.FirstAsync(x => x.Id == _firstTestMovie.Id);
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
        var response = await Client.GetAsync($"{_moviesBaseRoute}/upcoming");
        
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        responseDto.First(x => x.Id == title.Id.Value).FetchedAt
            .Should().NotBeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var responseDb = await Context.Titles
            .Where(x => x.Type == TitleType.Movie)
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertMovie(item, responseDto);
        }
    }
}