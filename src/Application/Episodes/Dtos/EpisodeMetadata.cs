using Domain.Episodes;
using Domain.Episodes.Attributes;
using Domain.Titles;

namespace Application.Episodes.Dtos;

public record EpisodeMetadata(
    string Provider,
    string ExternalId,
    string ExternalTitleId,
    string OriginalTitle,
    string? Overview,
    int Position,
    DateTime FetchedAt,
    int? Runtime,
    string? PosterUrl,
    DateTime? ReleaseDate,
    float? ExternalScore,
    int? ExternalScoreCount,
    List<LinkData>? AlternativeLinks,
    List<LinkData>? StreamingLinks
)
{
    public static Episode ToDomainModel(EpisodeMetadata episodeMetadata, TitleId titleId)
        => Episode.New(
            id: EpisodeId.New(),
            titleId: titleId,
            provider: episodeMetadata.Provider,
            externalId: episodeMetadata.ExternalId,
            originalTitle: episodeMetadata.OriginalTitle,
            overview: episodeMetadata.Overview,
            position: episodeMetadata.Position,
            fetchedAt: episodeMetadata.FetchedAt,
            EpisodeAttributes.New(
                runtime: episodeMetadata.Runtime,
                posterUrl: episodeMetadata.PosterUrl,
                releaseDate: episodeMetadata.ReleaseDate,
                externalScore: episodeMetadata.ExternalScore,
                externalScoreCount: episodeMetadata.ExternalScoreCount,
                alternativeLinks: episodeMetadata.AlternativeLinks,
                streamingLinks: episodeMetadata.StreamingLinks));
}