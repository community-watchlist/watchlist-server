using Domain.Watchlists;

namespace Api.Dtos.Watchlists;

public record WatchlistDto(
    Guid Id,
    Guid UserId,
    bool IsPublic,
    DateTime CreatedAt,
    WatchlistBannerDto? Banner)
{
    public static WatchlistDto FromDomainModel(Watchlist watchlist)
        => new(
            Id: watchlist.Id.Value,
            UserId: watchlist.UserId.Value,
            IsPublic: watchlist.IsPublic,
            CreatedAt: watchlist.CreatedAt,
            Banner: watchlist.Banner is not null
                ? WatchlistBannerDto.FromDomainModel(watchlist.Banner)
                : null);

    public record UpdateWatchlistDto(bool IsPublic);
}