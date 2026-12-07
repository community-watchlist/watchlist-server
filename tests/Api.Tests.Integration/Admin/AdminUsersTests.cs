using System.Net;
using System.Net.Http.Json;
using Api.Dtos.Users;
using Domain.Users;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Users;
using Xunit;

namespace Api.Tests.Integration.Admin;

public class AdminUsersTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly string _baseRoute;
    private readonly User _adminUser;
    private readonly User _regularUser;
    private readonly User _secondRegularUser;

    public AdminUsersTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _baseRoute = "admin/users";
        _adminUser = UsersTestData.AdminTestUser();
        _regularUser = UsersTestData.FirstTestUser();
        _secondRegularUser = UsersTestData.SecondTestUser();

        Client.DefaultRequestHeaders.Remove("X-Test-Clerk-Id");
        Client.DefaultRequestHeaders.Add("X-Test-Clerk-Id", _adminUser.ClerkId);
    }

    public async Task InitializeAsync()
    {
        await Context.Users.AddRangeAsync(_adminUser, _regularUser, _secondRegularUser);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Users.RemoveRange(Context.Users.IgnoreQueryFilters());
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    [Fact]
    public async Task ShouldGetAllUsersForAdmin()
    {
        // Act
        var response = await Client.GetAsync(_baseRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var dtos = await ReadFromJsonAsync<List<AdminUserDto>>(response);
        dtos.Should().NotBeNull();

        var dbUsers = await Context.Users
            .AsNoTracking()
            .ToListAsync();

        dtos.Should().HaveCount(dbUsers.Count);
        dtos.Should().BeEquivalentTo(dbUsers.Select(AdminUserDto.FromDomainModel));
    }

    [Fact]
    public async Task ShouldNotGetUsersBecauseUnauthorized()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await client.GetAsync(_baseRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ShouldNotGetUsersWhenUserIsNotAdmin()
    {
        // Arrange
        Client.DefaultRequestHeaders.Remove("X-Test-Clerk-Id");
        Client.DefaultRequestHeaders.Add("X-Test-Clerk-Id", _regularUser.ClerkId);

        // Act
        var response = await Client.GetAsync(_baseRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task ShouldGetUserById()
    {
        // Act
        var response = await Client.GetAsync($"{_baseRoute}/{_regularUser.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var dto = await ReadFromJsonAsync<AdminUserDto>(response);
        dto.Should().NotBeNull();
        dto!.Id.Should().Be(_regularUser.Id.Value);
        dto.Username.Should().Be(_regularUser.Username);
        dto.Email.Should().Be(_regularUser.Email);
        dto.Role.Should().Be(_regularUser.Role.ToString());
    }

    [Fact]
    public async Task ShouldNotGetUserByIdBecauseUserNotFound()
    {
        // Act
        var response = await Client.GetAsync($"{_baseRoute}/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldGetUserByUsername()
    {
        // Act
        var response = await Client.GetAsync($"{_baseRoute}/{_regularUser.Username}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var dto = await ReadFromJsonAsync<AdminUserDto>(response);
        dto.Should().NotBeNull();
        dto!.Id.Should().Be(_regularUser.Id.Value);
        dto.Username.Should().Be(_regularUser.Username);
        dto.Email.Should().Be(_regularUser.Email);
        dto.Role.Should().Be(_regularUser.Role.ToString());
    }

    [Fact]
    public async Task ShouldNotGetUserByUsernameBecauseUserNotFound()
    {
        // Act
        var response = await Client.GetAsync($"{_baseRoute}/non_existent_{Guid.NewGuid():N}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldUpdateUserRole()
    {
        // Arrange
        var request = new UpdateUserRoleDto(UserRole.Admin.ToString());

        // Act
        var response = await Client.PatchAsJsonAsync($"{_baseRoute}/{_regularUser.Id.Value}/role", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var dto = await ReadFromJsonAsync<AdminUserDto>(response);
        dto.Should().NotBeNull();
        dto!.Id.Should().Be(_regularUser.Id.Value);
        dto.Role.Should().Be(request.Role);

        var dbUser = await Context.Users
            .IgnoreQueryFilters()
            .AsNoTracking()
            .SingleAsync(x => x.Id == _regularUser.Id);

        dbUser.Role.ToString().Should().Be(request.Role);
    }

    [Fact]
    public async Task ShouldNotUpdateUserRoleBecauseUserNotFound()
    {
        // Arrange
        var request = new UpdateUserRoleDto(UserRole.Admin.ToString());

        // Act
        var response = await Client.PatchAsJsonAsync($"{_baseRoute}/{Guid.NewGuid()}/role", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldNotUpdateUserRoleBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new UpdateUserRoleDto("InvalidRole");

        // Act
        var response = await Client.PatchAsJsonAsync($"{_baseRoute}/{_regularUser.Id.Value}/role", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldNotUpdateOwnRole()
    {
        // Arrange
        var request = new UpdateUserRoleDto(UserRole.User.ToString());

        // Act
        var response = await Client.PatchAsJsonAsync($"{_baseRoute}/{_adminUser.Id.Value}/role", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dbAdmin = await Context.Users
            .IgnoreQueryFilters()
            .AsNoTracking()
            .SingleAsync(x => x.Id == _adminUser.Id);

        dbAdmin.Role.Should().Be(UserRole.Admin);
    }

    [Fact]
    public async Task ShouldDeleteUserByAdmin()
    {
        // Act
        var response = await Client.DeleteAsync($"{_baseRoute}/{_secondRegularUser.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var dto = await ReadFromJsonAsync<AdminUserDto>(response);
        dto.Should().NotBeNull();
        dto!.Id.Should().Be(_secondRegularUser.Id.Value);
        
        var dbUser = await Context.Users
            .IgnoreQueryFilters()
            .AsNoTracking()
            .SingleAsync(x => x.Id == _secondRegularUser.Id);

        dbUser.DeletedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task ShouldNotDeleteUserBecauseUserNotFound()
    {
        // Act
        var response = await Client.DeleteAsync($"{_baseRoute}/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldNotDeleteOwnAccount()
    {
        // Act
        var response = await Client.DeleteAsync($"{_baseRoute}/{_adminUser.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dbAdmin = await Context.Users
            .IgnoreQueryFilters()
            .AsNoTracking()
            .SingleAsync(x => x.Id == _adminUser.Id);

        dbAdmin.DeletedAt.Should().BeNull();
    }

    [Fact]
    public async Task ShouldRestoreUser()
    {
        // Arrange
        await Client.DeleteAsync($"{_baseRoute}/{_secondRegularUser.Id.Value}");

        // Act
        var response = await Client.PatchAsync($"{_baseRoute}/{_secondRegularUser.Id.Value}/restore", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var dto = await ReadFromJsonAsync<AdminUserDto>(response);
        dto.Should().NotBeNull();
        dto!.Id.Should().Be(_secondRegularUser.Id.Value);

        var dbUser = await Context.Users
            .IgnoreQueryFilters()
            .AsNoTracking()
            .SingleAsync(x => x.Id == _secondRegularUser.Id);

        dbUser.DeletedAt.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotRestoreUserBecauseUserIsNotDeleted()
    {
        // Act
        var response = await Client.PatchAsync($"{_baseRoute}/{_regularUser.Id.Value}/restore", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldNotRestoreUserBecauseUserNotFound()
    {
        // Act
        var response = await Client.PatchAsync($"{_baseRoute}/{Guid.NewGuid()}/restore", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}