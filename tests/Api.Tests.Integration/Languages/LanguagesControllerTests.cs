using System.Net;
using Api.Dtos;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Xunit;

namespace Api.Tests.Integration.Languages;

public class LanguagesControllerTests(IntegrationTestWebFactory factory) : BaseIntegrationTest(factory)
{
    private const string BaseRoute = "languages";

    [Fact]
    public async Task ShouldGetAllLanguages()
    {
        // Arrange
        var seededLanguages = await Context.Languages
            .AsNoTracking()
            .ToListAsync();

        // Act
        var response = await Client.GetAsync(BaseRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dtos = await ReadFromJsonAsync<List<LanguageDto>>(response);
        dtos.Should().NotBeNull();
        dtos!.Should().HaveCount(seededLanguages.Count);
        dtos.Should().BeEquivalentTo(seededLanguages.Select(LanguageDto.FromDomainModel));
    }

    [Fact]
    public async Task ShouldGetAllLanguagesWithoutToken()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var response = await client.GetAsync(BaseRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}