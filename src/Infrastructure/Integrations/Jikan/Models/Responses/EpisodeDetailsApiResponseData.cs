using System.Text.Json.Serialization;
using Application.Episodes.Dtos;
using Infrastructure.Integrations.Jikan.Mappings;

namespace Infrastructure.Integrations.Jikan.Models.Responses;

public record EpisodeDetailsApiResponseData(
    EpisodeDetailsApiData Data,
    ResponseMeta Meta
)
{
    [JsonPropertyName("data")] 
    public EpisodeDetailsApiData Data { get; init; } = new();
    
    [JsonPropertyName("meta")]
    public ResponseMeta Meta { get; init; } = new();
    
    public static EpisodeMetadata ToMetadata(EpisodeDetailsApiData response)
        => new(
            Provider: "jikan-edge",
            ExternalId: $"{response.MalId}-{response.Episode}",
            ExternalTitleId: response.MalId.ToString(),
            OriginalTitle: response.Title,
            Overview: response.Synopsis,
            Position: response.Episode,
            FetchedAt: DateTime.UtcNow,
            Runtime: DateMapper.ToMinutes(response.Duration, "HH:MM:SS"),
            PosterUrl: null,
            ReleaseDate: DateMapper.ToDateTime(response.Aired?.Split('(').First()),
            ExternalScore: null,
            ExternalScoreCount: null,
            AlternativeLinks: null,
            StreamingLinks: null
        );
}

public record EpisodeDetailsApiData
{
    [JsonPropertyName("malId")]
    public int MalId { get; init; }
    
    [JsonPropertyName("episode")]
    public int Episode { get; init; }
    
    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;
    
    [JsonPropertyName("titleAlternative")]
    public string? TitleAlternative { get; init; }
    
    [JsonPropertyName("duration")]
    public string? Duration { get; init; }
    
    [JsonPropertyName("aired")]
    public string? Aired { get; init; }
    
    [JsonPropertyName("synopsis")]
    public string? Synopsis { get; init; }
}