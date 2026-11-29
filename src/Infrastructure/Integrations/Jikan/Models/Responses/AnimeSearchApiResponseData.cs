using System.Text.Json.Serialization;
using Application.Titles.Dtos;
using Domain.Titles;
using Infrastructure.Integrations.Jikan.Mappings;

namespace Infrastructure.Integrations.Jikan.Models.Responses;

public record AnimeSearchApiResponseData
{
    [JsonPropertyName("data")]
    public List<AnimeSearchData> Data { get; init; } = [];
    
    [JsonPropertyName("meta")]
    public ResponseMetaWithPagination Meta { get; init; } = new();
    
    public static TitleMetadata ToMetadata(AnimeSearchData response)
        => new(
            Type: TitleType.Anime,
            Provider: "jikan-edge",
            ExternalId: response.MalId.ToString(),
            OriginalTitle: response.Title,
            Overview: response.Synopsis,
            Poster: new TitlePosterMetadata(
                OriginalFilename: response.ImageUrl.Split('/').Last().Split('.').First(),
                Url: response.ImageUrl),
            TitleReleaseStatus: null,
            FetchedAt: DateTime.UtcNow,
            Rating: RatingMapper.ToDomainModel(response.Rating),
            OriginalLanguage: null,
            ExternalScore: Single.TryParse(response.Score.ToString(), out float result) ? result : null,
            ExternalScoreCount: null,
            ReleaseDate: DateMapper.ToDateTime(response.StartDate, "YYYY-MM"),
            Episodes: response.Episodes,
            MediaType: response.Type);
}

public record AnimeSearchData
{
    [JsonPropertyName("malId")]
    public int MalId { get; init; }
    
    [JsonPropertyName("url")]
    public string Url { get; init; } = string.Empty;
    
    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;
    
    [JsonPropertyName("imageUrl")]
    public string ImageUrl { get; init; } = string.Empty;
    
    [JsonPropertyName("synopsis")]
    public string? Synopsis { get; init; }
    
    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;
    
    [JsonPropertyName("score")]
    public double? Score { get; init; }

    [JsonPropertyName("startDate")] 
    public string? StartDate { get; init; }

    [JsonPropertyName("endDate")]
    public string? EndDate { get; init; }
    
    [JsonPropertyName("members")]
    public int? Members { get; init; }
    
    [JsonPropertyName("episodes")]
    public int? Episodes { get; init; }
    
    [JsonPropertyName("rating")]
    public string? Rating { get; init; }
}