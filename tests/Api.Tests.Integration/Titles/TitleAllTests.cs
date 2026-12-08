using System.Net;
using System.Net.Http.Json;
using Api.Dtos.Titles;
using Domain.Titles;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Titles;
using Xunit;

namespace Api.Tests.Integration.Titles;

public class TitleAllTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly Title _firstTestMovie;
    private readonly Title _secondTestMovie;
    private readonly Title _firstTestAnime;
    private readonly Title _secondTestAnime;

    private readonly string _baseRoute;
    
    public TitleAllTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstTestMovie = MovieTitlesTestData.FirstTestMovie();
        _secondTestMovie = MovieTitlesTestData.SecondTestMovie();
        _firstTestAnime = AnimeTitlesTestData.FirstTestAnime();
        _secondTestAnime = AnimeTitlesTestData.SecondTestAnime();

        _baseRoute = "titles";
    }
    
    public async Task InitializeAsync()
    {
        await Context.Titles.AddRangeAsync(_firstTestMovie, _secondTestMovie, _firstTestAnime, _secondTestAnime);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Titles.RemoveRange(Context.Titles.IgnoreQueryFilters());
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
    
    [Fact]
    public async Task ShouldGetAllTitles()
    {
        // Act
        var response = await Client.GetAsync(_baseRoute);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles.ToListAsync();
        
        responseDb.Should().NotBeNull();
        responseDb.Count.Should().Be(responseDto.Count);
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertTitle(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetAllTitlesUnauthorized()
    {
        // Arrange
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();
        
        // Act
        var response = await unauthorizedClient.GetAsync(_baseRoute);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles.ToListAsync();
        
        responseDb.Should().NotBeNull();
        responseDb.Count.Should().Be(responseDto.Count);
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertTitle(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetTitleById()
    {
        // Act
        var response = await Client.GetAsync($"{_baseRoute}/{_firstTestAnime.Id}");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleDto>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles.FirstOrDefaultAsync(x=> x.Id == _firstTestAnime.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertTitle(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldGetTitleByIdUnauthorized()
    {
        // Arrange
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await unauthorizedClient.GetAsync($"{_baseRoute}/{_firstTestAnime.Id}");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseDto = await response.Content.ReadFromJsonAsync<TitleDto>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles.FirstOrDefaultAsync(x=> x.Id == _firstTestAnime.Id);
        
        responseDb.Should().NotBeNull();
        TitleAssertions.AssertTitle(responseDb, responseDto);
    }
    
    [Fact]
    public async Task ShouldNotGetTitleByIdBecauseNotFound()
    {
        // Act
        var response = await Client.GetAsync($"{_baseRoute}/{Guid.NewGuid()}");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    
    [Fact]
    public async Task ShouldGetTitlesBySearch()
    {
        // Arrange
        var query = "season";
        
        // Act
        var response = await Client.GetAsync($"{_baseRoute}/search?query={query}");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();

        var responseDb = await Context.Titles
            .Where(x => x.OriginalTitle.ToLower().Contains(query.ToLower()))
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        responseDb.Count.Should().Be(responseDto.Count);
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertTitle(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetTitlesBySearchUnauthorized()
    {
        // Arrange
        var query = "season";
        var unauthorizedClient = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await unauthorizedClient.GetAsync($"{_baseRoute}/search?query={query}");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        
        var responseDb = await Context.Titles
            .Where(x => x.OriginalTitle.ToLower().Contains(query.ToLower()))
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        responseDb.Count.Should().Be(responseDto.Count);
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertTitle(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetTitlesBySearchInUpperCase()
    {
        // Arrange
        var query = "SEASON";
        
        // Act
        var response = await Client.GetAsync($"{_baseRoute}/search?query={query}");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();

        var responseDb = await Context.Titles
            .Where(x => x.OriginalTitle.ToLower().Contains(query.ToLower()))
            .ToListAsync();
        
        responseDb.Should().NotBeNull();
        responseDb.Count.Should().Be(responseDto.Count);
        foreach (var item in responseDb)
        {
            TitleAssertions.AssertTitle(item, responseDto);
        }
    }
    
    [Fact]
    public async Task ShouldGetEmptyTitlesBySearch()
    {
        // Arrange
        var query = "queryofnonexistenttitle";
        
        // Act
        var response = await Client.GetAsync($"{_baseRoute}/search?query={query}");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseDto = await response.Content.ReadFromJsonAsync<IReadOnlyList<TitleShortDto>>();
        responseDto.Should().NotBeNull();
        responseDto.Should().BeEmpty();
    }
}