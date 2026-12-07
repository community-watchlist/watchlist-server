using System.Net;
using Api.Dtos;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Xunit;

namespace Api.Tests.Integration.Languages;

public class LanguagesControllerTests : BaseIntegrationTest
{
    private readonly string _baseRoute;

    public LanguagesControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _baseRoute = "languages";
    }

    [Fact]
    public async Task ShouldGetAllLanguages()
    {
        // Act
        var response = await Client.GetAsync(_baseRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dtos = await ReadFromJsonAsync<List<LanguageDto>>(response);
        dtos.Should().NotBeNull();

        var seededLanguages = await Context.Languages
            .AsNoTracking()
            .ToListAsync();

        dtos.Should().HaveCount(seededLanguages.Count);
        dtos.Should().BeEquivalentTo(seededLanguages.Select(LanguageDto.FromDomainModel));
    }

    [Fact]
    public async Task ShouldGetAllLanguagesWithoutToken()
    {
        // Arrange
        var client = Factory.WithWebHostBuilderMock().CreateClient();

        // Act
        var response = await client.GetAsync(_baseRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dtos = await ReadFromJsonAsync<List<LanguageDto>>(response);
        dtos.Should().NotBeNull();
        dtos.Should().NotBeEmpty();
    }
}