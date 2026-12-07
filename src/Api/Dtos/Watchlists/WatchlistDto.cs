using Domain.Watchlists;

namespace Api.Dtos.Watchlists;

public record WatchlistDto(
    Guid Id,
    Guid UserId,
    bool IsPublic,
    DateTime CreatedAt,
    string? BannerUrl)
{
    public static WatchlistDto FromDomainModel(Watchlist watchlist)
        => new(
            Id: watchlist.Id.Value,
            UserId: watchlist.UserId.Value,
            IsPublic: watchlist.IsPublic,
            CreatedAt: watchlist.CreatedAt,
            BannerUrl: watchlist.Banner?.FileUrl);
}

public record UpdateWatchlistDto(bool IsPublic);