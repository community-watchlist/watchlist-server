using Domain.Titles;
using Domain.Users;
using Domain.Watchlists;
using Domain.Watchlists.Items;

namespace Application.Watchlists.Exceptions;

public abstract class WatchlistException(WatchlistId watchlistId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public WatchlistId WatchlistId { get; } = watchlistId;
}

public class WatchlistNotFoundException(WatchlistId watchlistId)
    : WatchlistException(watchlistId, $"Watchlist with id {watchlistId} not found");

public class WatchlistUserNotFoundException(UserId userId)
    : WatchlistException(WatchlistId.Empty(), $"User with id {userId} not found");

public class WatchlistAlreadyExistsException(WatchlistId watchlistId, UserId userId)
    : WatchlistException(watchlistId, $"Watchlist already exists for user {userId} under id {watchlistId}");

public class WatchlistBannerNotFoundException(WatchlistId watchlistId)
    : WatchlistException(watchlistId, $"Watchlist banner for watchlist {watchlistId} not found");

public class WatchlistTitleNotFoundException(WatchlistId watchlistId, TitleId titleId)
    : WatchlistException(watchlistId, $"Title with id {titleId} not found");

public class WatchlistItemNotFoundException(WatchlistId watchlistId, WatchlistItemId itemId)
    : WatchlistException(watchlistId, $"Watchlist item with id {itemId} not found");

public class WatchlistItemAlreadyExistsException(WatchlistId watchlistId, TitleId titleId)
    : WatchlistException(watchlistId, $"Title {titleId} already exists in watchlist {watchlistId}");

public class WatchlistUnhandledException(WatchlistId watchlistId, Exception innerException)
    : WatchlistException(watchlistId, $"Unhandled exception for watchlist under id {watchlistId}", innerException);