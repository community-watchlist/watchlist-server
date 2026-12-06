using Domain.Titles;

namespace Api.Dtos.Titles;

public record TitleDto(
    Guid Id,
    string Type,
    string Provider,
    string Title,
    string? Overview,
    string ReleaseStatus,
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
    DateTime? AiredFrom,
    DateTime? AiredTo,
    string? BroadcastDay,
    string? BroadcastTime)
{
    public static TitleDto FromDomainModel(Title title)
        => new(
            title.Id.Value,
            title.Type.ToString(),
            title.Provider,
            title.OriginalTitle,
            title.Overview,
            title.TitleReleaseStatus.ToString(),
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
            title.Attributes?.Aired?.From,
            title.Attributes?.Aired?.From,
            title.Attributes?.Broadcast?.WeekDay.ToString(),
            title.Attributes?.Broadcast?.Time
        );
}