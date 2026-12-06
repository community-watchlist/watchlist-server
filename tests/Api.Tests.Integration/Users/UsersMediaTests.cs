using System.Net;
using System.Net.Http.Json;
using Api.Dtos.Users;
using Domain.Users;
using Domain.Users.Banner;
using Domain.Users.Picture;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Users;
using Xunit;

namespace Api.Tests.Integration.Users;

public class UsersMediaTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly User _firstTestUser;
    private readonly UserPicture _firstTestPicture;
    private readonly UserPicture _secondTestPicture;
    private readonly UserBanner _firstTestBanner;
    private readonly UserBanner _secondTestBanner;
    private readonly string _pictureRoute;
    private readonly string _bannerRoute;

    public UsersMediaTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstTestUser = UsersTestData.FirstTestUser();
        _firstTestPicture = UsersMediaTestData.FirstTestUserPicture(_firstTestUser.Id);
        _secondTestPicture = UsersMediaTestData.SecondTestUserPicture(_firstTestUser.Id);
        _firstTestBanner = UsersMediaTestData.FirstTestUserBanner(_firstTestUser.Id);
        _secondTestBanner = UsersMediaTestData.SecondTestUserBanner(_firstTestUser.Id);
        _pictureRoute = "users/me/picture";
        _bannerRoute = "users/me/banner";
    }

    public async Task InitializeAsync()
    {
        await Context.Users.AddAsync(_firstTestUser);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.UserPictures.RemoveRange(Context.UserPictures.IgnoreQueryFilters());
        Context.UserBanners.RemoveRange(Context.UserBanners.IgnoreQueryFilters());
        Context.Users.RemoveRange(Context.Users.IgnoreQueryFilters());
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    [Fact]
    public async Task ShouldCreateUserPicture()
    {
        // Arrange
        var request = new UpdateUserPictureDto(
            _firstTestPicture.OriginalFileName,
            _firstTestPicture.FileUrl);

        // Act
        var response = await Client.PutAsJsonAsync(_pictureRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var responseDto = await ReadFromJsonAsync<UserPictureDto>(response);
        responseDto.Should().NotBeNull();
        responseDto!.OriginalFileName.Should().Be(_firstTestPicture.OriginalFileName);
        responseDto.FileUrl.Should().Be(_firstTestPicture.FileUrl);

        var dbPicture = await Context.UserPictures
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == _firstTestUser.Id);

        dbPicture.Should().NotBeNull();
        dbPicture!.OriginalFileName.Should().Be(_firstTestPicture.OriginalFileName);
        dbPicture.FileUrl.Should().Be(_firstTestPicture.FileUrl);
    }

    [Fact]
    public async Task ShouldUpdateExistingUserPicture()
    {
        // Arrange
        await SeedPictureAsync();
        var request = new UpdateUserPictureDto(
            _secondTestPicture.OriginalFileName,
            _secondTestPicture.FileUrl);

        // Act
        var response = await Client.PutAsJsonAsync(_pictureRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var dbPictures = await Context.UserPictures
            .AsNoTracking()
            .Where(x => x.UserId == _firstTestUser.Id)
            .ToListAsync();

        var dbPicture = dbPictures.Should().ContainSingle().Subject;
        dbPicture.OriginalFileName.Should().Be(_secondTestPicture.OriginalFileName);
        dbPicture.FileUrl.Should().Be(_secondTestPicture.FileUrl);
    }

    [Fact]
    public async Task ShouldNotUpdateUserPictureBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new UpdateUserPictureDto("", "not-a-valid-url");

        // Act
        var response = await Client.PutAsJsonAsync(_pictureRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dbPicture = await Context.UserPictures
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == _firstTestUser.Id);

        dbPicture.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotUpdateUserPictureBecauseUnauthorized()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();
        var request = new UpdateUserPictureDto(
            _firstTestPicture.OriginalFileName,
            _firstTestPicture.FileUrl);

        // Act
        var response = await client.PutAsJsonAsync(_pictureRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ShouldDeleteUserPicture()
    {
        // Arrange
        await SeedPictureAsync();

        // Act
        var response = await Client.DeleteAsync(_pictureRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var dbPicture = await Context.UserPictures
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == _firstTestUser.Id);

        dbPicture.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotDeleteUserPictureBecausePictureNotFound()
    {
        // Act
        var response = await Client.DeleteAsync(_pictureRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldNotDeleteUserPictureBecauseUnauthorized()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await client.DeleteAsync(_pictureRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ShouldCreateUserBanner()
    {
        // Arrange
        var request = new UpdateUserBannerDto(
            _firstTestBanner.OriginalFileName,
            _firstTestBanner.FileUrl);

        // Act
        var response = await Client.PutAsJsonAsync(_bannerRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var responseDto = await ReadFromJsonAsync<UserBannerDto>(response);
        responseDto.Should().NotBeNull();
        responseDto!.OriginalFileName.Should().Be(_firstTestBanner.OriginalFileName);
        responseDto.FileUrl.Should().Be(_firstTestBanner.FileUrl);

        var dbBanner = await Context.UserBanners
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == _firstTestUser.Id);

        dbBanner.Should().NotBeNull();
        dbBanner!.OriginalFileName.Should().Be(_firstTestBanner.OriginalFileName);
        dbBanner.FileUrl.Should().Be(_firstTestBanner.FileUrl);
    }

    [Fact]
    public async Task ShouldUpdateExistingUserBanner()
    {
        // Arrange
        await SeedBannerAsync();
        var request = new UpdateUserBannerDto(
            _secondTestBanner.OriginalFileName,
            _secondTestBanner.FileUrl);

        // Act
        var response = await Client.PutAsJsonAsync(_bannerRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var dbBanners = await Context.UserBanners
            .AsNoTracking()
            .Where(x => x.UserId == _firstTestUser.Id)
            .ToListAsync();

        var dbBanner = dbBanners.Should().ContainSingle().Subject;
        dbBanner.OriginalFileName.Should().Be(_secondTestBanner.OriginalFileName);
        dbBanner.FileUrl.Should().Be(_secondTestBanner.FileUrl);
    }

    [Fact]
    public async Task ShouldNotUpdateUserBannerBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new UpdateUserBannerDto("", "");

        // Act
        var response = await Client.PutAsJsonAsync(_bannerRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dbBanner = await Context.UserBanners
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == _firstTestUser.Id);

        dbBanner.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotUpdateUserBannerBecauseUnauthorized()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();
        var request = new UpdateUserBannerDto(
            _firstTestBanner.OriginalFileName,
            _firstTestBanner.FileUrl);

        // Act
        var response = await client.PutAsJsonAsync(_bannerRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ShouldDeleteUserBanner()
    {
        // Arrange
        await SeedBannerAsync();

        // Act
        var response = await Client.DeleteAsync(_bannerRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var dbBanner = await Context.UserBanners
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == _firstTestUser.Id);

        dbBanner.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotDeleteUserBannerBecauseBannerNotFound()
    {
        // Act
        var response = await Client.DeleteAsync(_bannerRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldNotDeleteUserBannerBecauseUnauthorized()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await client.DeleteAsync(_bannerRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private async Task SeedPictureAsync()
    {
        await Context.UserPictures.AddAsync(_firstTestPicture);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    private async Task SeedBannerAsync()
    {
        await Context.UserBanners.AddAsync(_firstTestBanner);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
}