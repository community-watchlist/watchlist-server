using System.Text.Json.Serialization;

namespace Infrastructure.Integrations.Jikan.Models.Responses;

public record ResponseMeta
{
    [JsonPropertyName("cached")] 
    public bool Cached { get; init; }
    
    [JsonPropertyName("stale")]
    public bool Stale { get; init; }

    [JsonPropertyName("refreshFailed")]
    public bool RefreshFailed { get; init; }
    
    [JsonPropertyName("fetchedAt")]
    public DateTime FetchedAt { get; init; }
}

public record ResponseMetaWithPagination
{
    [JsonPropertyName("cached")] 
    public bool Cached { get; init; }
    
    [JsonPropertyName("stale")]
    public bool Stale { get; init; }

    [JsonPropertyName("refreshFailed")]
    public bool RefreshFailed { get; init; }
    
    [JsonPropertyName("fetchedAt")]
    public DateTime FetchedAt { get; init; }
    
    [JsonPropertyName("pagination")]
    public ResponsePagination? Pagination { get; init; }
}

public record ResponsePagination
{
    [JsonPropertyName("page")]
    public int Page { get; init; }
    
    [JsonPropertyName("limit")]
    public int Limit { get; init; }
    
    [JsonPropertyName("count")]
    public int Count { get; init; }
    
    [JsonPropertyName("total")]
    public int? Total { get; init; }
    
    [JsonPropertyName("hasNextPage")]
    public bool HasNextPage { get; init; }
}