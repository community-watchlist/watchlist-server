using System.Text.Json.Serialization;
using Application.Episodes.Dtos;
using Domain.Episodes.Attributes;
using Infrastructure.Integrations.Jikan.Mappings;

namespace Infrastructure.Integrations.Jikan.Models.Responses;

public record EpisodeApiResponseData(
    List<EpisodeApiData> Data,
    ResponseMetaWithPagination Meta
)
{
    [JsonPropertyName("data")] 
    public List<EpisodeApiData> Data { get; init; } = [];
    
    [JsonPropertyName("meta")] 
    public ResponseMetaWithPagination Meta { get; init; } = new();
    
    public static EpisodeMetadata ToMetadata(EpisodeApiData response, string animeId)
        => new(
            Provider: "jikan-edge",
            ExternalId: $"{animeId}@{response.Number}",
            ExternalTitleId: animeId,
            OriginalTitle: response.Title,
            Overview: null,
            Position: response.Number,
            FetchedAt: DateTime.UtcNow,
            Runtime: null,
            PosterUrl: null,
            ReleaseDate: DateMapper.ToDateTime(response.Aired),
            ExternalScore: Single.TryParse(response.Score.ToString(), out float result) ? result : null,
            ExternalScoreCount: null,
            AlternativeLinks: response.Url != null 
                ? [Link.New("MyAnimeList", response.Url)] 
                : null,
            StreamingLinks: null
        );
}

public record EpisodeApiData
{
    [JsonPropertyName("number")]
    public int Number { get; init; }

    [JsonPropertyName("title")] 
    public string Title { get; init; } = String.Empty;
    
    [JsonPropertyName("titleJapanese")]
    public string? TitleJapanese { get; init; }
    
    [JsonPropertyName("url")]
    public string? Url { get; init; }
    
    [JsonPropertyName("aired")]
    public string? Aired { get; init; }
    
    [JsonPropertyName("score")]
    public double? Score { get; init; }
    
    [JsonPropertyName("forumReplies")]
    public int? ForumReplies { get; init; }
    
    [JsonPropertyName("filler")]
    public bool Filler { get; init; }
    
    [JsonPropertyName("recap")]
    public bool Recap { get; init; }
}