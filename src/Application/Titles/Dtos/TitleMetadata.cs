using Domain.Titles;
using Domain.Titles.Attributes;

namespace Application.Titles.Dtos;

public record TitleMetadata(
    TitleType Type,
    string Provider,
    string ExternalId,
    string OriginalTitle,
    string? Overview,
    TitlePosterMetadata? Poster,
    TitleReleaseStatus? TitleReleaseStatus,
    DateTime FetchedAt,
    TitleRating? Rating,
    string? OriginalLanguage,
    float? ExternalScore,
    int? ExternalScoreCount,
    DateTime? ReleaseDate,
    int? Episodes,
    string? MediaType)
{
    public static Title ToDomainModel(TitleMetadata metadata)
        => Title.New(
            id: TitleId.New(),
            type: metadata.Type,
            provider: metadata.Provider,
            externalId: metadata.ExternalId,
            originalTitle: metadata.OriginalTitle,
            overview: metadata.Overview,
            titleReleaseStatus: metadata.TitleReleaseStatus,
            fetchedAt: metadata.FetchedAt,
            attributes: TitleAttributes.New(
                rating: metadata.Rating,
                backdropImageUrl: null,
                originalLanguage: metadata.OriginalLanguage,
                externalScore: metadata.ExternalScore,
                externalScoreCount: metadata.ExternalScoreCount,
                releaseDate: metadata.ReleaseDate,
                externalPopularity: null,
                runtime: null,
                episodes: metadata.Episodes,
                mediaType: metadata.MediaType,
                averageRuntime: null,
                aired: null,
                broadcast: null,
                alternativeLinks: null,
                socialLinks: null,
                streamingLinks: null,
                relations: null));
}