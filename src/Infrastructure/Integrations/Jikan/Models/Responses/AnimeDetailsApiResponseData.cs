using System.Text.Json.Serialization;
using Application.Genres.Dtos;
using Application.Titles.Dtos;
using Domain.Titles;
using Domain.Titles.Attributes;
using Infrastructure.Integrations.Jikan.Mappings;

namespace Infrastructure.Integrations.Jikan.Models.Responses;

public record AnimeDetailsApiResponseData
{
    [JsonPropertyName("data")] 
    public AnimeDetailsData Data { get; init; } = new();
    
    [JsonPropertyName("meta")]
    public ResponseMeta Meta { get; init; } = new();
    
    public static TitleDetailsMetadata ToMetadata(AnimeDetailsData response)
        => new(
            Type: TitleType.Anime,
            Provider: "jikan-edge",
            ExternalId: response.MalId.ToString(),
            OriginalTitle: response.Title,
            Overview: response.Synopsis,
            Poster: new TitlePosterMetadata(
                OriginalFilename: response.ImageUrl!.Split('/').Last().Split('.').First(),
                Url: response.ImageUrl),
            TitleReleaseStatus: ReleaseStatusMapper.ToDomainModel(response.Status),
            FetchedAt: DateTime.UtcNow,
            Rating: RatingMapper.ToDomainModel(response.Rating),
            BackdropImageUrl: null,
            OriginalLanguage: null,
            ExternalScore: Single.TryParse(response.Score.ToString(), out float result) ? result : null,
            ExternalScoreCount: response.ScoredBy,
            ReleaseDate: DateMapper.ToDateTime(response.Aired?.From) ?? null,
            ExternalPopularity: response.Popularity,
            Runtime: DurationMapper.ToMinutes(response.Duration, response.Episodes),
            Episodes: response.Episodes,
            MediaType: response.Type,
            AverageRuntime: DurationMapper.ToMinutes(response.Duration, response.Episodes),
            Aired: response.Aired?.From is null && response.Aired?.To is null
                ? null
                : AiredData.New(
                    DateMapper.ToDateTime(response.Aired.From),
                    DateMapper.ToDateTime(response.Aired.To)),
            Broadcast: DateMapper.ToWeekDay(response.Broadcast?.Day) is { } time 
                ? BroadcastData.New(time, response.Broadcast!.Time)
                : null,
            AlternativeLinks: [LinkData.New("MyAnimeList", response.Url)],
            SocialLinks: response.ExternalLinks.Select(x => LinkData.New(x.Name, x.Url)).ToList(),
            StreamingLinks: response.ExternalLinks.Select(x => LinkData.New(x.Name, x.Url)).ToList(),
            Relations: response.Relations.Select(x 
                => RelationData.New(RelationMapper.ToDomainModel(x.Relation), x.Title, x.MalId.ToString())).ToList(),
            Genres: response.Genres.Select(x => new GenreMetadata(x.MalId.ToString(), "jikan-edge", x.Name)).ToList());
}

public record AnimeDetailsData
{
    [JsonPropertyName("malId")]
    public int MalId { get; init; }

    [JsonPropertyName("url")]
    public string Url { get; init; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("titleEnglish")]
    public string? TitleEnglish { get; init; }

    [JsonPropertyName("titleJapanese")]
    public string? TitleJapanese { get; init; }

    [JsonPropertyName("titleSynonyms")]
    public List<string> TitleSynonyms { get; init; } = [];

    [JsonPropertyName("imageUrl")] 
    public string ImageUrl { get; init; } = String.Empty;

    [JsonPropertyName("images")] 
    public AnimeImages Images { get; init; } = new();

    [JsonPropertyName("trailer")]
    public Trailer? Trailer { get; init; }

    [JsonPropertyName("synopsis")]
    public string? Synopsis { get; init; }

    [JsonPropertyName("background")]
    public string? Background { get; init; }

    [JsonPropertyName("type")] 
    public string Type { get; init; } = String.Empty;

    [JsonPropertyName("episodes")]
    public int? Episodes { get; init; }

    [JsonPropertyName("status")]
    public string Status { get; init; } = string.Empty;

    [JsonPropertyName("airing")]
    public bool Airing { get; init; }

    [JsonPropertyName("aired")]
    public Aired? Aired { get; init; }

    [JsonPropertyName("season")]
    public string? Season { get; init; }

    [JsonPropertyName("year")]
    public int? Year { get; init; }

    [JsonPropertyName("broadcast")]
    public Broadcast? Broadcast { get; init; }

    [JsonPropertyName("studios")]
    public List<MalEntry> Studios { get; init; } = [];

    [JsonPropertyName("producers")]
    public List<MalEntry> Producers { get; init; } = [];

    [JsonPropertyName("licensors")]
    public List<MalEntry> Licensors { get; init; } = [];

    [JsonPropertyName("genres")]
    public List<MalEntry> Genres { get; init; } = [];

    [JsonPropertyName("themes")]
    public List<MalEntry> Themes { get; init; } = [];

    [JsonPropertyName("demographics")]
    public List<MalEntry> Demographics { get; init; } = [];

    [JsonPropertyName("duration")]
    public string? Duration { get; init; }

    [JsonPropertyName("rating")]
    public string? Rating { get; init; }

    [JsonPropertyName("score")]
    public double? Score { get; init; }

    [JsonPropertyName("scoredBy")]
    public int? ScoredBy { get; init; }

    [JsonPropertyName("rank")]
    public int? Rank { get; init; }

    [JsonPropertyName("popularity")]
    public int? Popularity { get; init; }

    [JsonPropertyName("members")]
    public int? Members { get; init; }

    [JsonPropertyName("favorites")]
    public int? Favorites { get; init; }

    [JsonPropertyName("source")]
    public string? Source { get; init; }

    [JsonPropertyName("relations")]
    public List<AnimeRelation> Relations { get; init; } = [];

    [JsonPropertyName("externalLinks")]
    public List<ExternalLink> ExternalLinks { get; init; } = [];

    [JsonPropertyName("streaming")]
    public List<StreamingPlatform> Streaming { get; init; } = [];
}

public record AnimeImages
{
    [JsonPropertyName("small")]
    public string Small { get; init; } = string.Empty;
    
    [JsonPropertyName("medium")]
    public string Medium { get; init; } = string.Empty;
    
    [JsonPropertyName("large")]
    public string Large { get; init; } = string.Empty;
}

public record Trailer
{
    [JsonPropertyName("youtubeId")]
    public string? YoutubeId { get; init; }
    
    [JsonPropertyName("url")]
    public string? Url { get; init; }
    
    [JsonPropertyName("embedUrl")]
    public string? EmbedUrl { get; init; }
}

public record Aired
{
    [JsonPropertyName("from")]
    public DateOnly? From { get; init; }
    
    [JsonPropertyName("to")]
    public DateOnly? To { get; init; }
    
    [JsonPropertyName("string")]
    public string? String { get; init; }
}

public record Broadcast
{
    [JsonPropertyName("day")]
    public string? Day { get; init; }
    
    [JsonPropertyName("time")]
    public string? Time { get; init; }
    
    [JsonPropertyName("timezone")]
    public string? Timezone { get; init; }
    
    [JsonPropertyName("string")]
    public string? String { get; init; }
}

public record MalEntry
{
    [JsonPropertyName("malId")]
    public int MalId { get; init; }
    
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;
    
    [JsonPropertyName("url")]
    public string Url { get; init; } = string.Empty;
}

public record AnimeRelation
{
    [JsonPropertyName("relation")]
    public string Relation { get; init; } = string.Empty;
    
    [JsonPropertyName("malId")]
    public int MalId { get; init; }
    
    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;
    
    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;
}

public record ExternalLink
{
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; init; } = string.Empty;
}

public record StreamingPlatform
{
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; init; } = string.Empty;

    [JsonPropertyName("available")]
    public bool Available { get; init; }
}