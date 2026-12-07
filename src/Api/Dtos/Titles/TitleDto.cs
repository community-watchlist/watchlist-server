using Domain.Titles;
using Domain.Titles.Attributes;
using Common = Domain.Common;

namespace Api.Dtos.Titles;

public record TitleDto(
    Guid Id,
    string Type,
    string Provider,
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
            title.Attributes?.Aired?.From,
            title.Attributes?.Aired?.From,
            title.Attributes?.Broadcast?.WeekDay.ToString(),
            title.Attributes?.Broadcast?.Time
        );
}

public record CreateTitleDto(
    string TitleType,
    string Provider,
    string ExternalId,
    string Title,
    string? Overview,
    string? ReleaseStatus
);

public record UpdateTitleDto(
    string TitleType,
    string Provider,
    string ExternalId,
    string Title,
    string? Overview,
    string ReleaseStatus,
    UpdateTitleAttributesDto? Attributes
);

public record UpdateTitleAttributesDto(
    string? Rating,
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
    UpdateTitleAiredDto? Aired,
    UpdateTitleBroadcatsDto? Broadcast,
    List<UpdateTitleLinkDto>? AlternaliveLinks,
    List<UpdateTitleLinkDto>? SocialLinks,
    List<UpdateTitleLinkDto>? StreamingLinks,
    List<UpdateTitleRelationDto>? Relations)
{
    public static TitleAttributes ToDomainModel(UpdateTitleAttributesDto data)
        => TitleAttributes.New(
            data.Rating != null ? TitleRating.From(data.Rating) : null,
            data.BackdropImageUrl,
            data.OriginalLanguage,
            data.ExternalScore,
            data.ExternalScoreCount,
            data.ReleaseDate,
            data.ExternalPopularity,
            data.Runtime,
            data.Episodes,
            data.MediaType,
            data.AverateRuntime,
            data.Aired != null ? UpdateTitleAiredDto.ToDomainModel(data.Aired) : null,
            data.Broadcast != null ? UpdateTitleBroadcatsDto.ToDomainModel(data.Broadcast) : null,
            data.AlternaliveLinks?.Select(UpdateTitleLinkDto.ToDomainModel).ToList(),
            data.SocialLinks?.Select(UpdateTitleLinkDto.ToDomainModel).ToList(),
            data.StreamingLinks?.Select(UpdateTitleLinkDto.ToDomainModel).ToList(),
            data.Relations?.Select(UpdateTitleRelationDto.ToDomainModel).ToList()
        );
}

public record UpdateTitleAiredDto(
    DateTime? From,
    DateTime? To)
{
    public static AiredData ToDomainModel(UpdateTitleAiredDto data)
        => AiredData.New(data.From, data.To);
}

public record UpdateTitleBroadcatsDto(
    string WeekDay,
    string? Time)
{
    public static BroadcastData ToDomainModel(UpdateTitleBroadcatsDto data)
        => BroadcastData.New(Common.WeekDay.From(data.WeekDay), data.Time);
}

public record UpdateTitleLinkDto(
    string? SiteName,
    string Url)
{
    public static LinkData ToDomainModel(UpdateTitleLinkDto data)
        => LinkData.New(data.SiteName, data.Url);
}

public record UpdateTitleRelationDto(
    string RelationType,
    string? TitleTitle,
    string ExternalId
)
{
    public static RelationData ToDomainModel(UpdateTitleRelationDto data)
        => RelationData.New(TitleRelationType.From(data.RelationType), data.TitleTitle, data.ExternalId);
}