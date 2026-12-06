using Domain.Titles;
using Domain.Users;
using Domain.Watchlists;
using Domain.Watchlists.Banner;
using Domain.Watchlists.Items;
using Domain.Watchlists.Items.Attributes;

namespace Tests.Data.Watchlists;

public static class WatchlistsTestData
{
    public static Watchlist FirstTestWatchlist(UserId userId) => Watchlist.New(
        id: WatchlistId.New(),
        userId: userId);

    public static WatchlistBanner FirstTestWatchlistBanner(WatchlistId watchlistId) => WatchlistBanner.New(
        id: WatchlistBannerId.New(),
        watchlistId: watchlistId,
        originalFilename: "first-watchlist-banner.jpg",
        fileUrl: "https://cdn.example.com/watchlist-banners/first-banner.jpg");

    public static WatchlistBanner SecondTestWatchlistBanner(WatchlistId watchlistId) => WatchlistBanner.New(
        id: WatchlistBannerId.New(),
        watchlistId: watchlistId,
        originalFilename: "second-watchlist-banner.png",
        fileUrl: "https://cdn.example.com/watchlist-banners/second-banner.png");

    public static WatchlistItem FirstTestWatchlistItem(WatchlistId watchlistId, TitleId titleId) => WatchlistItem.New(
        id: WatchlistItemId.New(),
        watchlistId: watchlistId,
        titleId: titleId,
        status: WatchlistItemStatus.Watching,
        progress: 5,
        tags: "fantasy,adventure",
        notes: "Great pacing so far",
        attributes: WatchlistItemAttributes.New(
            startedAt: DateTime.UtcNow.AddDays(-7),
            finishedAt: null));

    public static WatchlistItem SecondTestWatchlistItem(WatchlistId watchlistId, TitleId titleId) => WatchlistItem.New(
        id: WatchlistItemId.New(),
        watchlistId: watchlistId,
        titleId: titleId,
        status: WatchlistItemStatus.Completed,
        progress: 62,
        tags: "drama,crime",
        notes: "Masterpiece",
        attributes: WatchlistItemAttributes.New(
            startedAt: DateTime.UtcNow.AddMonths(-2),
            finishedAt: DateTime.UtcNow.AddDays(-10)));

    public static WatchlistItem ThirdTestWatchlistItem(WatchlistId watchlistId, TitleId titleId) => WatchlistItem.New(
        id: WatchlistItemId.New(),
        watchlistId: watchlistId,
        titleId: titleId,
        status: WatchlistItemStatus.Planned,
        progress: 0,
        tags: "sci-fi",
        notes: "Watch on weekend",
        attributes: WatchlistItemAttributes.Empty());
}