using System.Net;
using Api.Dtos;
using Api.Dtos.Genres;
using Domain.Genres;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Genres;
using Xunit;

namespace Api.Tests.Integration.Genres;

public class GenresControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly Genre _firstTestGenre;
    private readonly Genre _secondTestGenre;
    private readonly string _baseRoute;
    private readonly string _firstGenreRoute;
    
    public GenresControllerTests(IntegrationTestWebFactory factory)
        : base(factory)
    {
        _firstTestGenre = GenresTestData.FirstTestGenre();
        _secondTestGenre = GenresTestData.SecondTestGenre();
        _baseRoute = "genres";
        _firstGenreRoute = $"genres/{_firstTestGenre.Id}";
        
    }

    public async Task InitializeAsync()
    {
        Context.Genres.AddRange(_firstTestGenre, _secondTestGenre);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Genres.RemoveRange(_firstTestGenre, _secondTestGenre);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
    
    [Fact]
    public async Task ShouldGetAllGenres()
    {
        // Act
        var response = await Client.GetAsync(_baseRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var dtos = await ReadFromJsonAsync<List<GenreDto>>(response);
        dtos.Should().NotBeNull();

        var dbGenres = await Context.Genres
            .AsNoTracking()
            .ToListAsync();

        dtos.Should().HaveCount(dbGenres.Count);
        dtos.Should().BeEquivalentTo(dbGenres.Select(GenreDto.FromDomainModel));
    }
    
    [Fact]
    public async Task ShouldGetGenreById()
    {
        // Act
        var response = await Client.GetAsync(_firstGenreRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var dto = await ReadFromJsonAsync<GenreDto>(response);
        dto.Should().NotBeNull();

        var dbGenre = await Context.Genres
            .AsNoTracking()
            .SingleAsync(x => x.Id == _firstTestGenre.Id);

        dto!.Id.Should().Be(dbGenre.Id.Value);
        dto.Name.Should().Be(dbGenre.OriginalName);
        dto.CreatedAt.Should().Be(dbGenre.CreatedAt);
    }

    [Fact]
    public async Task ShouldGetAllGenresWithoutToken()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await client.GetAsync(_baseRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var dtos = await ReadFromJsonAsync<List<GenreDto>>(response);
        dtos.Should().NotBeNull();

        var dbGenres = await Context.Genres
            .AsNoTracking()
            .ToListAsync();

        dtos.Should().NotBeEmpty();
        dtos.Should().HaveCount(dbGenres.Count);
        dtos.Should().BeEquivalentTo(dbGenres.Select(GenreDto.FromDomainModel));
    }
}