using Domain.Episodes;
using Domain.Episodes.Attributes;

namespace Api.Dtos.Episodes;

public record EpisodeDto(
    Guid Id,
    Guid TitleId,
    string Provider,
    string ExternalId,
    string Title,
    string? Overview,
    int Position,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? DeletedAt,
    DateTime? FetchedAt,
    int? Runtime,
    string? PosterUrl,
    DateTime? ReleaseDate,
    float? ExternalScore,
    int? ExternalScoreCount,
    List<Link>? AlternativeLinks,
    List<Link>? StreamingLinks)
{
    public static EpisodeDto FromDomainModel(Episode episode)
        => new(
            episode.Id.Value,
            episode.TitleId.Value,
            episode.Provider,
            episode.ExternalId,
            episode.OriginalTitle,
            episode.Overview,
            episode.Position,
            episode.CreatedAt,
            episode.UpdatedAt,
            episode.DeletedAt,
            episode.FetchedAt,
            episode.Attributes?.Runtime,
            episode.Attributes?.PosterUrl,
            episode.Attributes?.ReleaseDate,
            episode.Attributes?.ExternalScore,
            episode.Attributes?.ExternalScoreCount,
            episode.Attributes?.AlternativeLinks?.Select(Link.FromDomainModel).ToList(),
            episode.Attributes?.StreamingLinks?.Select(Link.FromDomainModel).ToList()
        );
}
    
public record Link(
    string? SiteName,
    string Url)
{
    public static Link FromDomainModel(LinkData data) 
        => new(data.SiteName, data.Url);
    
    public static LinkData ToDomainModel(Link data)
        => LinkData.New(data.SiteName, data.Url);
}

public record CreateEpisodeDto(
    Guid TitleId,
    string Provider,
    string ExternalId,
    string Title,
    string? Overview,
    int Position
);

public record UpdateEpisodeDto(
    Guid Id,
    string Provider,
    string ExternalId,
    string Title,
    string? Overview,
    int Position,
    UpdateEpisodeAttributesDto? Attributes
);

public record UpdateEpisodeAttributesDto(
    int? Runtime,
    string? PosterUrl,
    DateTime? ReleaseDate,
    float? ExternalScore,
    int? ExternalScoreCount,
    List<Link>? AlternativeLinks,
    List<Link>? StreamingLinks)
{
    public static EpisodeAttributes ToDomainModel(UpdateEpisodeAttributesDto data)
        => EpisodeAttributes.New(
            data.Runtime,
            data.PosterUrl,
            data.ReleaseDate,
            data.ExternalScore,
            data.ExternalScoreCount,
            data.AlternativeLinks?.Select(Link.ToDomainModel).ToList(),
            data.StreamingLinks?.Select(Link.ToDomainModel).ToList()
        );
}