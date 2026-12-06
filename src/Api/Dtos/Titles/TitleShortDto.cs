using Domain.Titles;

namespace Api.Dtos.Titles;

public record TitleShortDto(
    Guid Id,
    string Type,
    string Provider,
    string Title,
    string? Overview,
    string ReleaseStatus,
    string? TitlePosterUrl,
    DateTime? FetchedAt,
    string TitleRating,
    float? ExternalScore,
    int? ExternalScoreCount,
    DateTime? ReleaseDate)
{
    public static TitleShortDto FromDomainModel(Title title)
        => new(
            title.Id.Value,
            title.Type.ToString(),
            title.Provider,
            title.OriginalTitle,
            title.Overview,
            title.TitleReleaseStatus.ToString(),
            title.Poster?.FileUrl,
            title.FetchedAt,
            title.Attributes?.Rating.ToString() ?? Domain.Titles.Attributes.TitleRating.NR.ToString(),
            title.Attributes?.ExternalScore,
            title.Attributes?.ExternalScoreCount,
            title.Attributes?.ReleaseDate
        );
}