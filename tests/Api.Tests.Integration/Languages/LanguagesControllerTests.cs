using System.Net;
using Api.Dtos;
using Domain.Languages;
using FluentAssertions;
using Tests.Common;
using Tests.Data.Languages;
using Xunit;

namespace Api.Tests.Integration.Languages;

public class LanguagesControllerTests : BaseIntegrationTest
{
    private readonly List<Language> _testLanguages;
    private readonly string _baseRoute;

    public LanguagesControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _testLanguages =
        [
            LanguagesTestData.EnglishLanguage(),
            LanguagesTestData.SpanishLanguage(),
            LanguagesTestData.JapaneseLanguage(),
            LanguagesTestData.UkrainianLanguage()
        ];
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
        dtos!.Should().HaveCount(_testLanguages.Count);
        dtos.Should().BeEquivalentTo(_testLanguages.Select(LanguageDto.FromDomainModel));
    }

    [Fact]
    public async Task ShouldGetAllLanguagesWithoutToken()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var response = await client.GetAsync(_baseRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}