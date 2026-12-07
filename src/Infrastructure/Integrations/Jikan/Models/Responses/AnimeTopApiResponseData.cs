using System.Text.Json.Serialization;
using Application.Titles.Dtos;
using Domain.Titles;
using Infrastructure.Integrations.Jikan.Mappings;

namespace Infrastructure.Integrations.Jikan.Models.Responses;

public record AnimeTopApiResponseData
{
    [JsonPropertyName("data")] 
    public List<AnimeTopData> Data { get; init; } = [];
    
    [JsonPropertyName("meta")] 
    public ResponseMetaWithPagination Meta { get; init; } = new();
    
    public static TitleMetadata ToMetadata(AnimeTopData response)
        => new(
            Type: TitleType.Anime,
            Provider: "jikan-edge",
            ExternalId: response.MalId.ToString(),
            OriginalTitle: response.Title,
            Overview: null,
            Poster: new TitlePosterMetadata(
                OriginalFilename: response.ImageUrl.Split('/').Last().Split('.').First(),
                Url: response.ImageUrl),
            TitleReleaseStatus: null,
            FetchedAt: DateTime.UtcNow,
            Rating: null,
            OriginalLanguage: null,
            ExternalScore: Single.TryParse(response.Score.ToString(), out float result) ? result : null,
            ExternalScoreCount: null,
            ReleaseDate: DateMapper.ToDateTime(response.StartDate?.Split('-')[0], "MMM YYYY"),
            Episodes: response.Episodes,
            MediaType: response.Type);
}

public record AnimeTopData
{
    [JsonPropertyName("malId")]
    public int MalId { get; init; }
    [JsonPropertyName("title")]
    public string Title { get; init; } = String.Empty;
    [JsonPropertyName("imageUrl")]
    public string ImageUrl { get; init; } = String.Empty;
    [JsonPropertyName("score")]
    public double? Score { get; init; }
    [JsonPropertyName("type")]
    public string Type { get; init; } = String.Empty;
    [JsonPropertyName("episodes")]
    public int? Episodes { get; init; }
    [JsonPropertyName("startDate")]
    public string? StartDate { get; init; }
    [JsonPropertyName("members")]
    public int? Members { get; init; }
}