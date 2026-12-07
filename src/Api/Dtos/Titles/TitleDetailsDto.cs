using Domain.Titles;
using Domain.Titles.Attributes;

namespace Api.Dtos.Titles;

public record TitleDetailsDto(
    Guid Id,
    string Type,
    string Provider,
    string ExternalId,
    string Title,
    string? Overview,
    string ReleaseStatus,
    string? TitlePosterUrl,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? DeletedAt,
    DateTime? FetchedAt,
    string TitleRating,
    string? BackdropImageUrl,
    string? OriginalLanguage,
    float? ExternalScore,
    int? ExternalScoreCount,
    DateTime? ReleaseDate,
    decimal? ExternalPopularity,
    int? Runtime,
    int? Episodes,
    string? MediaType,
    int? AverateRuntime,
    Aired? Aired,
    Broadcast? Broadcast,
    List<Link>? AlternativeLinks,
    List<Link>? SocialLinks,
    List<Link>? StreamingLinks,
    List<Relation>? Relations)
{
    public static TitleDetailsDto FromDomainModel(Title title)
        => new(
            title.Id.Value,
            title.Type.ToString(),
            title.Provider,
            title.ExternalId,
            title.OriginalTitle,
            title.Overview,
            title.TitleReleaseStatus.ToString(),
            title.Poster?.FileUrl,
            title.CreatedAt,
            title.UpdatedAt,
            title.DeletedAt,
            title.FetchedAt,
            title.Attributes?.Rating.ToString() ?? Domain.Titles.Attributes.TitleRating.NR.ToString(),
            title.Attributes?.BackdropImageUrl,
            title.Attributes?.OriginalLanguage,
            title.Attributes?.ExternalScore,
            title.Attributes?.ExternalScoreCount,
            title.Attributes?.ReleaseDate,
            title.Attributes?.ExternalPopularity,
            title.Attributes?.Runtime,
            title.Attributes?.Episodes,
            title.Attributes?.MediaType,
            title.Attributes?.AverageRuntime,
            Aired.FromDomainModel(title.Attributes?.Aired),
            Broadcast.FromDomainModel(title.Attributes?.Broadcast),
            title.Attributes?.AlternativeLinks?.Select(Link.FromDomainModel).ToList(),
            title.Attributes?.SocialLinks?.Select(Link.FromDomainModel).ToList(),
            title.Attributes?.StreamingLinks?.Select(Link.FromDomainModel).ToList(),
            title.Attributes?.Relations?.Select(Relation.FromDomainModel).ToList()
        );
}

public record Aired(
    DateTime? From,
    DateTime? To)
{
    public static Aired? FromDomainModel(AiredData? data)
        => data != null
            ? new(data.From, data.To)
            : null;
}

public record Broadcast(
    string WeekDay,
    string? Time)
{
    public static Broadcast? FromDomainModel(BroadcastData? data)
        => data != null
            ? new(data.WeekDay.ToString(), data.Time)
            : null; 
}

public record Link(
    string? SiteName,
    string Url)
{
    public static Link FromDomainModel(LinkData data) 
        => new(data.SiteName, data.Url);
}

public record Relation(
    string Type,
    string? Title,
    string ExternalId)
{
    public static Relation FromDomainModel(RelationData data) 
        => new(
            data.TitleRelationType.ToString(),
            data.OriginalTitle,
            data.ExternalId
        );
}