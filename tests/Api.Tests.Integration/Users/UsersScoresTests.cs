using System.Net;
using System.Net.Http.Json;
using Api.Dtos.Users;
using Domain.Episodes;
using Domain.Titles;
using Domain.Users;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Episodes;
using Tests.Data.Titles;
using Tests.Data.Users;
using Xunit;

namespace Api.Tests.Integration.Users;

public class UsersScoresTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly User _firstTestUser;
    private readonly Title _firstTestTitle;
    private readonly Episode _firstTestEpisode;
    private readonly string _titleScoresBaseRoute;
    private readonly string _firstTitleScoreRoute;
    private readonly string _episodeScoresBaseRoute;
    private readonly string _firstEpisodeScoreRoute;

    public UsersScoresTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstTestUser = UsersTestData.FirstTestUser();
        _firstTestTitle = TitlesTestData.FirstTestTitle();
        _firstTestEpisode = EpisodesTestData.FirstTestEpisode(_firstTestTitle.Id);
        _titleScoresBaseRoute = "users/me/scores/title";
        _firstTitleScoreRoute = $"{_titleScoresBaseRoute}/{_firstTestTitle.Id.Value}";
        _episodeScoresBaseRoute = "users/me/scores/episode";
        _firstEpisodeScoreRoute = $"{_episodeScoresBaseRoute}/{_firstTestEpisode.Id.Value}";
    }

    public async Task InitializeAsync()
    {
        await Context.Users.AddAsync(_firstTestUser);
        await Context.Titles.AddAsync(_firstTestTitle);
        await Context.Episodes.AddAsync(_firstTestEpisode);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.UserScoreEpisodes.RemoveRange(Context.UserScoreEpisodes);
        Context.UserScoreTitles.RemoveRange(Context.UserScoreTitles);
        Context.Episodes.RemoveRange(Context.Episodes.IgnoreQueryFilters());
        Context.Titles.RemoveRange(Context.Titles.IgnoreQueryFilters());
        Context.Users.RemoveRange(Context.Users.IgnoreQueryFilters());
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    [Fact]
    public async Task ShouldSetTitleScore()
    {
        // Arrange
        var request = new UpdateUserScoreTitleDto(9);

        // Act
        var response = await Client.PutAsJsonAsync(_firstTitleScoreRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var responseDto = await ReadFromJsonAsync<UserScoreTitleDto>(response);
        responseDto.Should().NotBeNull();
        responseDto!.TitleId.Should().Be(_firstTestTitle.Id.Value);
        responseDto.Score.Should().Be(9);

        var dbScore = await Context.UserScoreTitles
            .AsNoTracking()
            .SingleAsync(x => x.UserId == _firstTestUser.Id && x.TitleId == _firstTestTitle.Id);

        dbScore.Score.Should().Be(9);
    }

    [Fact]
    public async Task ShouldUpdateExistingTitleScore()
    {
        // Arrange
        await Client.PutAsJsonAsync(_firstTitleScoreRoute, new UpdateUserScoreTitleDto(7));
        var updateRequest = new UpdateUserScoreTitleDto(10);

        // Act
        var response = await Client.PutAsJsonAsync(_firstTitleScoreRoute, updateRequest);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var dbScore = await Context.UserScoreTitles
            .AsNoTracking()
            .SingleAsync(x => x.UserId == _firstTestUser.Id && x.TitleId == _firstTestTitle.Id);

        dbScore.Score.Should().Be(10);
    }

    [Fact]
    public async Task ShouldNotSetTitleScoreBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new UpdateUserScoreTitleDto(0);

        // Act
        var response = await Client.PutAsJsonAsync(_firstTitleScoreRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dbScore = await Context.UserScoreTitles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == _firstTestUser.Id && x.TitleId == _firstTestTitle.Id);

        dbScore.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotSetTitleScoreBecauseTitleNotFound()
    {
        // Arrange
        var nonExistentRoute = $"{_titleScoresBaseRoute}/{Guid.NewGuid()}";
        var request = new UpdateUserScoreTitleDto(8);

        // Act
        var response = await Client.PutAsJsonAsync(nonExistentRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldDeleteTitleScore()
    {
        // Arrange
        await Client.PutAsJsonAsync(_firstTitleScoreRoute, new UpdateUserScoreTitleDto(8));

        // Act
        var response = await Client.DeleteAsync(_firstTitleScoreRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var dbScore = await Context.UserScoreTitles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == _firstTestUser.Id && x.TitleId == _firstTestTitle.Id);

        dbScore.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotDeleteTitleScoreBecauseScoreNotFound()
    {
        // Act
        var response = await Client.DeleteAsync(_firstTitleScoreRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldSetEpisodeScore()
    {
        // Arrange
        var request = new UpdateUserScoreEpisodeDto(8);

        // Act
        var response = await Client.PutAsJsonAsync(_firstEpisodeScoreRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var responseDto = await ReadFromJsonAsync<UserScoreEpisodeDto>(response);
        responseDto.Should().NotBeNull();
        responseDto!.EpisodeId.Should().Be(_firstTestEpisode.Id.Value);
        responseDto.Score.Should().Be(8);

        var dbScore = await Context.UserScoreEpisodes
            .AsNoTracking()
            .SingleAsync(x => x.UserId == _firstTestUser.Id && x.EpisodeId == _firstTestEpisode.Id);

        dbScore.Score.Should().Be(8);
    }

    [Fact]
    public async Task ShouldUpdateExistingEpisodeScore()
    {
        // Arrange
        await Client.PutAsJsonAsync(_firstEpisodeScoreRoute, new UpdateUserScoreEpisodeDto(6));
        var updateRequest = new UpdateUserScoreEpisodeDto(9);

        // Act
        var response = await Client.PutAsJsonAsync(_firstEpisodeScoreRoute, updateRequest);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var dbScore = await Context.UserScoreEpisodes
            .AsNoTracking()
            .SingleAsync(x => x.UserId == _firstTestUser.Id && x.EpisodeId == _firstTestEpisode.Id);

        dbScore.Score.Should().Be(9);
    }

    [Fact]
    public async Task ShouldNotSetEpisodeScoreBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new UpdateUserScoreEpisodeDto(15);

        // Act
        var response = await Client.PutAsJsonAsync(_firstEpisodeScoreRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dbScore = await Context.UserScoreEpisodes
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == _firstTestUser.Id && x.EpisodeId == _firstTestEpisode.Id);

        dbScore.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotSetEpisodeScoreBecauseEpisodeNotFound()
    {
        // Arrange
        var request = new UpdateUserScoreEpisodeDto(7);

        // Act
        var response = await Client.PutAsJsonAsync($"{_episodeScoresBaseRoute}/{Guid.NewGuid()}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldDeleteEpisodeScore()
    {
        // Arrange
        await Client.PutAsJsonAsync(_firstEpisodeScoreRoute, new UpdateUserScoreEpisodeDto(9));

        // Act
        var response = await Client.DeleteAsync(_firstEpisodeScoreRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var dbScore = await Context.UserScoreEpisodes
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == _firstTestUser.Id && x.EpisodeId == _firstTestEpisode.Id);

        dbScore.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotDeleteEpisodeScoreBecauseScoreNotFound()
    {
        // Act
        var response = await Client.DeleteAsync(_firstEpisodeScoreRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    
    [Fact]
    public async Task ShouldNotSetTitleScoreBecauseUnauthorized()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();
        var request = new UpdateUserScoreTitleDto(8);

        // Act
        var response = await client.PutAsJsonAsync(_firstTitleScoreRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ShouldNotDeleteTitleScoreBecauseUnauthorized()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await client.DeleteAsync(_firstTitleScoreRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ShouldNotSetEpisodeScoreBecauseUnauthorized()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();
        var request = new UpdateUserScoreEpisodeDto(8);

        // Act
        var response = await client.PutAsJsonAsync(_firstEpisodeScoreRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ShouldNotDeleteEpisodeScoreBecauseUnauthorized()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await client.DeleteAsync(_firstEpisodeScoreRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}