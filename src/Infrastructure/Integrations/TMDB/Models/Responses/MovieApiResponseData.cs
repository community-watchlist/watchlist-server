using System.Text.Json.Serialization;
using Application.Titles.Dtos;
using Domain.Titles;
using Domain.Titles.Attributes;

namespace Infrastructure.Integrations.TMDB.Models.Responses;

public record MovieApiResponseData
{
    [JsonPropertyName("adult")]
    public bool Adult { get; init; }

    [JsonPropertyName("backdrop_path")]
    public string? BackdropPath { get; init; }

    [JsonPropertyName("genre_ids")]
    public List<int> GenreIds { get; init; } = [];

    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("original_language")]
    public string OriginalLanguage { get; init; } = string.Empty;

    [JsonPropertyName("original_title")]
    public string OriginalTitle { get; init; } = string.Empty;

    [JsonPropertyName("overview")]
    public string Overview { get; init; } = string.Empty;

    [JsonPropertyName("popularity")]
    public double Popularity { get; init; }

    [JsonPropertyName("poster_path")]
    public string? PosterPath { get; init; }

    [JsonPropertyName("release_date")]
    public string? ReleaseDate { get; init; }

    [JsonPropertyName("softcore")]
    public bool Softcore { get; init; }

    [JsonPropertyName("video")]
    public bool Video { get; init; }

    [JsonPropertyName("vote_average")]
    public double VoteAverage { get; init; }

    [JsonPropertyName("vote_count")]
    public int VoteCount { get; init; }

    [JsonPropertyName("media_type")]
    public string? MediaType { get; init; }
    
    public static TitleMetadata ToMetadata(MovieApiResponseData response, TitleRating rating) 
        => new TitleMetadata(
            Type: TitleType.Movie,
            Provider: "tmdb",
            ExternalId: response.Id.ToString(),
            OriginalTitle: response.Title,
            Overview: response.Overview,
            Poster: response.PosterPath != null
                ? new TitlePosterMetadata(
                    OriginalFilename: response.PosterPath.TrimStart('/').Split('.').First(),
                    Url: $"https://image.tmdb.org/t/p/original{response.PosterPath}")
                : null,
            TitleReleaseStatus: null,
            FetchedAt: DateTime.UtcNow,
            Rating: rating,
            OriginalLanguage: response.OriginalLanguage,
            ExternalScore: (float)response.VoteAverage,
            ExternalScoreCount: response.VoteCount,
            ReleaseDate: !String.IsNullOrWhiteSpace(response.ReleaseDate)
                ? DateTime.TryParse(response.ReleaseDate, out var date) ? date.ToUniversalTime() : null
                : null,
            Episodes: null,
            MediaType: response.MediaType);

    public static RelationData ToTitleRelation(MovieApiResponseData response)
        => RelationData.New(
            titleRelationType: TitleRelationType.Other,
            originalTitle: response.OriginalTitle,
            externalId: response.Id.ToString());
}