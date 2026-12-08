using System.Net;
using System.Net.Http.Json;
using Api.Dtos.Users;
using Domain.Users;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Users;
using Xunit;

namespace Api.Tests.Integration.Users;

public class UsersProfileTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly User _firstTestUser;
    private readonly User _secondTestUser;
    private readonly User _thirdTestUser;
    private readonly string _baseRoute;
    private readonly string _meRoute;

    public UsersProfileTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstTestUser = UsersTestData.FirstTestUser();
        _secondTestUser = UsersTestData.SecondTestUser();
        _thirdTestUser = UsersTestData.ThirdTestUser();
        _baseRoute = "users";
        _meRoute = "users/me";
    }

    public async Task InitializeAsync()
    {
        await Context.Users.AddRangeAsync(_firstTestUser, _secondTestUser);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Watchlists.RemoveRange(Context.Watchlists);
        Context.Users.RemoveRange(Context.Users.IgnoreQueryFilters());
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    [Fact]
    public async Task ShouldGetCurrentUser()
    {
        // Act
        var response = await Client.GetAsync(_meRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dto = await ReadFromJsonAsync<UserDto>(response);
        dto.Should().NotBeNull();
        
        var dbUser = await Context.Users
            .AsNoTracking()
            .SingleAsync(x => x.Id == _firstTestUser.Id);
        
        dto!.Id.Should().Be(dbUser.Id.Value);
        dto.Username.Should().Be(dbUser.Username);
        dto.DisplayName.Should().Be(dbUser.DisplayName);
        dto.Email.Should().Be(dbUser.Email);
        dto.Bio.Should().Be(dbUser.Bio);
        dto.LanguageCode.Should().Be(dbUser.LanguageCode.ToString());
        dto.Attributes.Should().NotBeNull();
        dto.Attributes!.BirthDate.Should().Be(dbUser.Attributes.BirthDate);
        dto.Attributes.Website.Should().Be(dbUser.Attributes.Website);
        dto.Attributes.Location.Should().Be(dbUser.Attributes.Location);
    }

    [Fact]
    public async Task ShouldNotGetCurrentUserBecauseUnauthorized()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await client.GetAsync(_meRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ShouldGetUserByUsername()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await client.GetAsync($"{_baseRoute}/{_firstTestUser.Username}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dto = await ReadFromJsonAsync<UserDto>(response);
        dto.Should().NotBeNull();
        dto!.Id.Should().Be(_firstTestUser.Id.Value);
        dto.Username.Should().Be(_firstTestUser.Username);
        dto.DisplayName.Should().Be(_firstTestUser.DisplayName);
        dto.Email.Should().Be(_firstTestUser.Email);
        dto.Bio.Should().Be(_firstTestUser.Bio);
        dto.LanguageCode.Should().Be(_firstTestUser.LanguageCode.ToString());
        dto.Attributes.Should().NotBeNull();
        dto.Attributes!.BirthDate.Should().Be(_firstTestUser.Attributes.BirthDate);
        dto.Attributes.Website.Should().Be(_firstTestUser.Attributes.Website);
        dto.Attributes.Location.Should().Be(_firstTestUser.Attributes.Location);
    }

    [Fact]
    public async Task ShouldNotGetUserByUsernameBecauseUserNotFound()
    {
        // Act
        var response = await Client.GetAsync($"{_baseRoute}/non_existent_username_{Guid.NewGuid():N}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldUpdateCurrentUser()
    {
        // Arrange
        var request = new UpdateUserDto(
            _thirdTestUser.Username,
            _thirdTestUser.DisplayName,
            _thirdTestUser.Email,
            _thirdTestUser.Bio,
            _thirdTestUser.LanguageCode.ToString(),
            new UserAttributesDto(
                _thirdTestUser.Attributes.BirthDate,
                _thirdTestUser.Attributes.Website,
                _thirdTestUser.Attributes.Location));

        // Act
        var response = await Client.PutAsJsonAsync(_meRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        
        var responseDto = await ReadFromJsonAsync<UserDto>(response);
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().Be(_firstTestUser.Id.Value);
        responseDto.Username.Should().Be(_thirdTestUser.Username);
        responseDto.DisplayName.Should().Be(_thirdTestUser.DisplayName);
        responseDto.Email.Should().Be(_thirdTestUser.Email);
        responseDto.Bio.Should().Be(_thirdTestUser.Bio);
        responseDto.LanguageCode.Should().Be(_thirdTestUser.LanguageCode.ToString());
        responseDto.Attributes.Should().NotBeNull();
        responseDto.Attributes!.BirthDate.Should().Be(_thirdTestUser.Attributes.BirthDate);
        responseDto.Attributes.Website.Should().Be(_thirdTestUser.Attributes.Website);
        responseDto.Attributes.Location.Should().Be(_thirdTestUser.Attributes.Location);

        var dbUser = await Context.Users
            .AsNoTracking()
            .SingleAsync(x => x.Id == _firstTestUser.Id);

        dbUser.Username.Should().Be(_thirdTestUser.Username);
        dbUser.DisplayName.Should().Be(_thirdTestUser.DisplayName);
        dbUser.Email.Should().Be(_thirdTestUser.Email);
        dbUser.Bio.Should().Be(_thirdTestUser.Bio);
        dbUser.LanguageCode.ToString().Should().Be(_thirdTestUser.LanguageCode.ToString());
        dbUser.Attributes.BirthDate.Should().Be(_thirdTestUser.Attributes.BirthDate);
        dbUser.Attributes.Website.Should().Be(_thirdTestUser.Attributes.Website);
        dbUser.Attributes.Location.Should().Be(_thirdTestUser.Attributes.Location);
    }

    [Fact]
    public async Task ShouldUpdateCurrentUserWithSameUsername()
    {
        // Arrange
        var request = new UpdateUserDto(
            _firstTestUser.Username,
            "Updated Display Name",
            _firstTestUser.Email,
            "Updated bio",
            _firstTestUser.LanguageCode.ToString(),
            null);

        // Act
        var response = await Client.PutAsJsonAsync(_meRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var dbUser = await Context.Users
            .AsNoTracking()
            .SingleAsync(x => x.Id == _firstTestUser.Id);

        dbUser.Username.Should().Be(_firstTestUser.Username);
        dbUser.DisplayName.Should().Be("Updated Display Name");
        dbUser.Bio.Should().Be("Updated bio");
        dbUser.Attributes.BirthDate.Should().BeNull();
        dbUser.Attributes.Website.Should().BeNull();
        dbUser.Attributes.Location.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotUpdateCurrentUserBecauseUsernameAlreadyTaken()
    {
        // Arrange
        var request = new UpdateUserDto(
            _secondTestUser.Username,
            "New Display Name",
            _firstTestUser.Email,
            "New bio",
            _firstTestUser.LanguageCode.ToString(),
            null);

        // Act
        var response = await Client.PutAsJsonAsync(_meRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbFirst = await Context.Users
            .AsNoTracking()
            .SingleAsync(x => x.Id == _firstTestUser.Id);

        dbFirst.Username.Should().Be(_firstTestUser.Username);
        dbFirst.DisplayName.Should().Be(_firstTestUser.DisplayName);
        dbFirst.Email.Should().Be(_firstTestUser.Email);
        dbFirst.Bio.Should().Be(_firstTestUser.Bio);
        dbFirst.LanguageCode.ToString().Should().Be(_firstTestUser.LanguageCode.ToString());
        dbFirst.Attributes.BirthDate.Should().Be(_firstTestUser.Attributes.BirthDate);
        dbFirst.Attributes.Website.Should().Be(_firstTestUser.Attributes.Website);
        dbFirst.Attributes.Location.Should().Be(_firstTestUser.Attributes.Location);
    }

    [Fact]
    public async Task ShouldNotUpdateCurrentUserBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new UpdateUserDto(
            "",
            "",
            "not-an-email",
            null,
            "invalid_lang",
            null);

        // Act
        var response = await Client.PutAsJsonAsync(_meRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dbUser = await Context.Users
            .AsNoTracking()
            .SingleAsync(x => x.Id == _firstTestUser.Id);

        dbUser.Username.Should().Be(_firstTestUser.Username);
        dbUser.DisplayName.Should().Be(_firstTestUser.DisplayName);
        dbUser.Email.Should().Be(_firstTestUser.Email);
        dbUser.Bio.Should().Be(_firstTestUser.Bio);
        dbUser.LanguageCode.ToString().Should().Be(_firstTestUser.LanguageCode.ToString());
        dbUser.Attributes.BirthDate.Should().Be(_firstTestUser.Attributes.BirthDate);
        dbUser.Attributes.Website.Should().Be(_firstTestUser.Attributes.Website);
        dbUser.Attributes.Location.Should().Be(_firstTestUser.Attributes.Location);
    }

    [Fact]
    public async Task ShouldDeleteCurrentUser()
    {
        // Act
        var response = await Client.DeleteAsync(_meRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var dbUser = await Context.Users
            .AsNoTracking()
            .IgnoreQueryFilters()
            .SingleOrDefaultAsync(x => x.Id == _firstTestUser.Id);

        dbUser.Should().NotBeNull();
        dbUser!.DeletedAt.Should().NotBeNull();
    }
    
    [Fact]
    public async Task ShouldNotUpdateCurrentUserBecauseUnauthorized()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();
        var request = new UpdateUserDto(
            _thirdTestUser.Username,
            _thirdTestUser.DisplayName,
            _thirdTestUser.Email,
            _thirdTestUser.Bio,
            _thirdTestUser.LanguageCode.ToString(),
            null);

        // Act
        var response = await client.PutAsJsonAsync(_meRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
    
    [Fact]
    public async Task ShouldNotDeleteUserBecauseUnauthorized()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await client.DeleteAsync(_meRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}