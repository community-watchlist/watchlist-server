using System.Text.Json.Serialization;

namespace Infrastructure.Integrations.TMDB.Models.Responses;

public record MovieApiResponseMeta
{
    [JsonPropertyName("page")]
    public int Page { get; init; }

    [JsonPropertyName("results")] 
    public List<MovieApiResponseData> Results { get; init; } = [];
    
    [JsonPropertyName("total_pages")]
    public int TotalPages { get; init; }
    
    [JsonPropertyName("total_results")]
    public int TotalResults { get; init; }
}