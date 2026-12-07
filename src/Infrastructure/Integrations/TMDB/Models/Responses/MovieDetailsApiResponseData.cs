using System.Text.Json.Serialization;
using Application.Genres.Dtos;
using Application.Titles.Dtos;
using Domain.Titles;
using Domain.Titles.Attributes;
using Infrastructure.Integrations.TMDB.Mappings;

namespace Infrastructure.Integrations.TMDB.Models.Responses;

public record MovieDetailsApiResponseData
{
    [JsonPropertyName("adult")]
    public bool Adult { get; init; }

    [JsonPropertyName("backdrop_path")]
    public string? BackdropPath { get; init; }

    [JsonPropertyName("belongs_to_collection")]
    public CollectionData? BelongsToCollection { get; init; }

    [JsonPropertyName("budget")]
    public long Budget { get; init; }

    [JsonPropertyName("genres")]
    public List<GenreData> Genres { get; init; } = [];

    [JsonPropertyName("homepage")]
    public string? Homepage { get; init; }

    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("imdb_id")]
    public string? ImdbId { get; init; }

    [JsonPropertyName("origin_country")]
    public List<string> OriginCountry { get; init; } = [];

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

    [JsonPropertyName("production_companies")]
    public List<ProductionCompanyData> ProductionCompanies { get; init; } = [];

    [JsonPropertyName("production_countries")]
    public List<ProductionCountryData> ProductionCountries { get; init; } = [];

    [JsonPropertyName("release_date")]
    public string? ReleaseDate { get; init; }

    [JsonPropertyName("revenue")]
    public long Revenue { get; init; }

    [JsonPropertyName("runtime")]
    public int? Runtime { get; init; }

    [JsonPropertyName("softcore")]
    public bool Softcore { get; init; }

    [JsonPropertyName("spoken_languages")]
    public List<SpokenLanguageData> SpokenLanguages { get; init; } = [];

    [JsonPropertyName("status")]
    public string Status { get; init; } = string.Empty;

    [JsonPropertyName("tagline")]
    public string? Tagline { get; init; }

    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("video")]
    public bool Video { get; init; }

    [JsonPropertyName("vote_average")]
    public double VoteAverage { get; init; }

    [JsonPropertyName("vote_count")]
    public int VoteCount { get; init; }

    public static TitleDetailsMetadata ToMetadata(
        MovieDetailsApiResponseData response,
        TitleRating rating,
        List<RelationData>? recommendedMovies
        )
        => new(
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
            TitleReleaseStatus: ReleaseStatusMapper.ToDomainModel(response.Status),
            FetchedAt: DateTime.UtcNow,
            Rating: rating,
            BackdropImageUrl: $"https://image.tmdb.org/t/p/original{response.BackdropPath}",
            OriginalLanguage: response.OriginalLanguage,
            ExternalScore: (float)response.VoteAverage,
            ExternalScoreCount: response.VoteCount,
            ReleaseDate: !String.IsNullOrWhiteSpace(response.ReleaseDate)
                ? DateTime.TryParse(response.ReleaseDate, out var date) ? date.ToUniversalTime() : null
                : null,
            ExternalPopularity: (decimal)response.Popularity,
            Runtime: response.Runtime,
            Episodes: null,
            MediaType: null,
            AverageRuntime: null,
            Aired: null,
            Broadcast: null,
            AlternativeLinks: [LinkData.New("IMDB", $"https://www.imdb.com/title/{response.ImdbId}")],
            SocialLinks: null,
            StreamingLinks: null,
            Relations: recommendedMovies,
            Genres: response.Genres.Select(x => new GenreMetadata(x.Id.ToString(), "tmdb", x.Name)).ToList());
}

public record CollectionData
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("poster_path")]
    public string? PosterPath { get; init; }

    [JsonPropertyName("backdrop_path")]
    public string? BackdropPath { get; init; }
}

public record GenreData
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;
}

public record ProductionCompanyData
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("logo_path")]
    public string? LogoPath { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("origin_country")]
    public string OriginCountry { get; init; } = string.Empty;
}

public record ProductionCountryData
{
    [JsonPropertyName("iso_3166_1")]
    public string Iso3166_1 { get; init; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;
}

public record SpokenLanguageData
{
    [JsonPropertyName("english_name")]
    public string EnglishName { get; init; } = string.Empty;

    [JsonPropertyName("iso_639_1")]
    public string Iso639_1 { get; init; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;
}
