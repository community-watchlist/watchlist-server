using System.Text.Json.Serialization;

namespace Infrastructure.Integrations.TMDB.Models.Responses;

public record ReleaseDatesApiResponseData
{
    [JsonPropertyName("iso_3166_1")]
    public string Iso3166_1 { get; init; } = string.Empty;

    [JsonPropertyName("release_dates")]
    public List<ReleaseDateData> ReleaseDates { get; init; } = [];
}

public record ReleaseDateData
{
    [JsonPropertyName("certification")]
    public string Certification { get; init; } = string.Empty;

    [JsonPropertyName("descriptors")]
    public List<string> Descriptors { get; init; } = [];

    [JsonPropertyName("iso_639_1")]
    public string Iso639_1 { get; init; } = string.Empty;

    [JsonPropertyName("note")]
    public string Note { get; init; } = string.Empty;

    [JsonPropertyName("release_date")]
    public DateTimeOffset ReleaseDate { get; init; }

    [JsonPropertyName("type")]
    public int Type { get; init; }
}