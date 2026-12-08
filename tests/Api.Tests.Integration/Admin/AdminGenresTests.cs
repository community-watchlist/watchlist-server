using System.Net;
using System.Net.Http.Json;
using Api.Dtos.Genres;
using Domain.Genres;
using Domain.Users;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Genres;
using Tests.Data.Users;
using Xunit;

namespace Api.Tests.Integration.Admin;

public class AdminGenresTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly string _baseRoute;
    private readonly User _adminUser;
    private readonly User _regularUser;
    private readonly Genre _firstTestGenre;
    private readonly Genre _secondTestGenre;

    public AdminGenresTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _baseRoute = "admin/genres";
        _adminUser = UsersTestData.AdminTestUser();
        _regularUser = UsersTestData.FirstTestUser();
        _firstTestGenre = GenresTestData.FirstTestGenre();
        _secondTestGenre = GenresTestData.SecondTestGenre();

        Client.DefaultRequestHeaders.Remove("X-Test-Clerk-Id");
        Client.DefaultRequestHeaders.Add("X-Test-Clerk-Id", _adminUser.ClerkId);
    }

    public async Task InitializeAsync()
    {
        await Context.Users.AddRangeAsync(_adminUser, _regularUser);
        await Context.Genres.AddRangeAsync(_firstTestGenre, _secondTestGenre);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Genres.RemoveRange(Context.Genres.IgnoreQueryFilters());
        Context.Users.RemoveRange(Context.Users.IgnoreQueryFilters());
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    [Fact]
    public async Task ShouldCreateGenre()
    {
        // Arrange
        var request = new CreateGenreDto("Sci-Fi");

        // Act
        var response = await Client.PostAsJsonAsync(_baseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var dto = await ReadFromJsonAsync<GenreDto>(response);
        dto.Should().NotBeNull();
        dto!.Name.Should().Be(request.Name);

        var dbGenre = await Context.Genres
            .AsNoTracking()
            .SingleAsync(x => x.Id == new GenreId(dto.Id));

        dbGenre.OriginalName.Should().Be(request.Name);
        dto.CreatedAt.Should().BeCloseTo(dbGenre.CreatedAt, TimeSpan.FromMilliseconds(5));
    }

    [Fact]
    public async Task ShouldNotCreateGenreBecauseNameAlreadyExists()
    {
        // Arrange
        var request = new CreateGenreDto(_firstTestGenre.OriginalName);

        // Act
        var response = await Client.PostAsJsonAsync(_baseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task ShouldNotCreateGenreBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new CreateGenreDto("");

        // Act
        var response = await Client.PostAsJsonAsync(_baseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldNotCreateGenreBecauseUnauthorized()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();
        var request = new CreateGenreDto("Sci-Fi");

        // Act
        var response = await client.PostAsJsonAsync(_baseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ShouldNotCreateGenreWhenUserIsNotAdmin()
    {
        // Arrange
        Client.DefaultRequestHeaders.Remove("X-Test-Clerk-Id");
        Client.DefaultRequestHeaders.Add("X-Test-Clerk-Id", _regularUser.ClerkId);
        var request = new CreateGenreDto("Sci-Fi");

        // Act
        var response = await Client.PostAsJsonAsync(_baseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task ShouldUpdateGenre()
    {
        // Arrange
        var request = new UpdateGenreDto("Thriller");

        // Act
        var response = await Client.PutAsJsonAsync($"{_baseRoute}/{_firstTestGenre.Id.Value}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var dto = await ReadFromJsonAsync<GenreDto>(response);
        dto.Should().NotBeNull();
        dto!.Id.Should().Be(_firstTestGenre.Id.Value);
        dto.Name.Should().Be(request.Name);

        var dbGenre = await Context.Genres
            .AsNoTracking()
            .SingleAsync(x => x.Id == _firstTestGenre.Id);

        dbGenre.OriginalName.Should().Be(request.Name);
        dto.CreatedAt.Should().BeCloseTo(dbGenre.CreatedAt, TimeSpan.FromMilliseconds(5));
    }

    [Fact]
    public async Task ShouldNotUpdateGenreBecauseGenreNotFound()
    {
        // Arrange
        var request = new UpdateGenreDto("Thriller");

        // Act
        var response = await Client.PutAsJsonAsync($"{_baseRoute}/{Guid.NewGuid()}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldNotUpdateGenreBecauseNameAlreadyExists()
    {
        // Arrange
        var request = new UpdateGenreDto(_secondTestGenre.OriginalName);

        // Act
        var response = await Client.PutAsJsonAsync($"{_baseRoute}/{_firstTestGenre.Id.Value}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task ShouldNotUpdateGenreBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new UpdateGenreDto("");

        // Act
        var response = await Client.PutAsJsonAsync($"{_baseRoute}/{_firstTestGenre.Id.Value}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldNotUpdateGenreBecauseUnauthorized()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();
        var request = new UpdateGenreDto("Thriller");

        // Act
        var response = await client.PutAsJsonAsync($"{_baseRoute}/{_firstTestGenre.Id.Value}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ShouldNotUpdateGenreWhenUserIsNotAdmin()
    {
        // Arrange
        Client.DefaultRequestHeaders.Remove("X-Test-Clerk-Id");
        Client.DefaultRequestHeaders.Add("X-Test-Clerk-Id", _regularUser.ClerkId);
        var request = new UpdateGenreDto("Thriller");

        // Act
        var response = await Client.PutAsJsonAsync($"{_baseRoute}/{_firstTestGenre.Id.Value}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task ShouldDeleteGenre()
    {
        // Act
        var response = await Client.DeleteAsync($"{_baseRoute}/{_firstTestGenre.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var dbGenre = await Context.Genres
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == _firstTestGenre.Id);

        dbGenre.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotDeleteGenreBecauseGenreNotFound()
    {
        // Act
        var response = await Client.DeleteAsync($"{_baseRoute}/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldNotDeleteGenreBecauseUnauthorized()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await client.DeleteAsync($"{_baseRoute}/{_firstTestGenre.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ShouldNotDeleteGenreWhenUserIsNotAdmin()
    {
        // Arrange
        Client.DefaultRequestHeaders.Remove("X-Test-Clerk-Id");
        Client.DefaultRequestHeaders.Add("X-Test-Clerk-Id", _regularUser.ClerkId);

        // Act
        var response = await Client.DeleteAsync($"{_baseRoute}/{_firstTestGenre.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}