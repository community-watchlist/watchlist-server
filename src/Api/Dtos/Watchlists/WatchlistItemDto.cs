using Domain.Watchlists.Items;
using Domain.Watchlists.Items.Attributes;

namespace Api.Dtos.Watchlists;

public record WatchlistItemDto(
    Guid Id,
    Guid WatchlistId,
    Guid TitleId,
    string Status,
    int Progress,
    string? Tags,
    string? Notes,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    WatchlistItemDto.WatchlistItemAttributesDto? Attributes)
{
    public static WatchlistItemDto FromDomainModel(WatchlistItem item)
        => new(
            Id: item.Id.Value,
            WatchlistId: item.WatchlistId.Value,
            TitleId: item.TitleId.Value,
            Status: item.Status.ToString(),
            Progress: item.Progress,
            Tags: item.Tags,
            Notes: item.Notes,
            CreatedAt: item.CreatedAt,
            UpdatedAt: item.UpdatedAt,
            Attributes: item.Attributes is not null
                ? WatchlistItemAttributesDto.FromDomainModel(item.Attributes)
                : null);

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
}