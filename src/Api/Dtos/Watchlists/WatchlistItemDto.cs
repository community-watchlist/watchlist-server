using Domain.Titles.Attributes;
using Domain.Watchlists.Items;
using Domain.Watchlists.Items.Attributes;

namespace Api.Dtos.Watchlists;

public record WatchlistItemDto(
    Guid Id,
    Guid WatchlistId,
    string Status,
    int Progress,
    string? Tags,
    string? Notes,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    WatchlistItemAttributesDto? Attributes,
    TitleInfo TitleInfo)
{
    public static WatchlistItemDto FromDomainModel(WatchlistItem item)
        => new(
            Id: item.Id.Value,
            WatchlistId: item.WatchlistId.Value,
            Status: item.Status.ToString(),
            Progress: item.Progress,
            Tags: item.Tags,
            Notes: item.Notes,
            CreatedAt: item.CreatedAt,
            UpdatedAt: item.UpdatedAt,
            Attributes: item.Attributes is not null
                ? WatchlistItemAttributesDto.FromDomainModel(item.Attributes)
                : null,
            TitleInfo: new TitleInfo(
                Id: item.Title?.Id.Value ?? Guid.Empty,   
                Type: item.Title?.Type.ToString(),
                Title: item.Title?.OriginalTitle,
                Overview: item.Title?.Overview,
                ReleaseStatus: item.Title?.TitleReleaseStatus.ToString(),
                TitleRating: item.Title?.Attributes?.Rating.ToString() ?? TitleRating.NR.ToString(),
                ReleaseDate: item.Title?.Attributes?.ReleaseDate,
                ExternalScore: item.Title?.Attributes?.ExternalScore));
}

public record WatchlistItemAttributesDto(
    DateTime? StartedAt,
    DateTime? FinishedAt)
{
    public static WatchlistItemAttributesDto FromDomainModel(WatchlistItemAttributes attributes)
        => new(
            StartedAt: attributes.StartedAt,
            FinishedAt: attributes.FinishedAt);
}

public record CreateWatchlistItemDto(
    Guid TitleId,
    string Status,
    int? Progress,
    string? Tags,
    string? Notes,
    DateTime? StartedAt,
    DateTime? FinishedAt);

public record UpdateWatchlistItemDto(
    string Status,
    int? Progress,
    string? Tags,
    string? Notes,
    DateTime? StartedAt,
    DateTime? FinishedAt);  

public record TitleInfo(
    Guid Id,
    string Type,
    string Title,
    string? Overview,
    string ReleaseStatus,
    string TitleRating,
    float? ExternalScore,
    DateTime? ReleaseDate);