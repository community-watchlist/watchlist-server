using Domain.Episodes;

namespace Api.Dtos.Episodes;

public record EpisodeShortDto(
    Guid Id,
    Guid TitleId,
    string Provider,
    string Title,
    string? Overview,
    int Position,
    DateTime? FetchedAt,
    int? Runtime,
    string? PosterUrl,
    DateTime? ReleaseDate,
    float? ExternalScore,
    int? ExternalScoreCount)
{
    public static EpisodeShortDto FromDomainModel(Episode episode)
        => new(
            episode.Id.Value,
            episode.TitleId.Value,
            episode.Provider,
            episode.OriginalTitle,
            episode.Overview,
            episode.Position,
            episode.FetchedAt,
            episode.Attributes?.Runtime,
            episode.Attributes?.PosterUrl,
            episode.Attributes?.ReleaseDate,
            episode.Attributes?.ExternalScore,
            episode.Attributes?.ExternalScoreCount
        );
}