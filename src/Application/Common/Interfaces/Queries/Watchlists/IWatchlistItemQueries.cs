using Domain.Users;
using Domain.Watchlists;
using Domain.Watchlists.Items;
using LanguageExt;

namespace Application.Common.Interfaces.Queries.Watchlists;

public interface IWatchlistItemQueries
{
    Task<IReadOnlyList<WatchlistItem>> GetAllByWatchlistId(WatchlistId watchlistId, CancellationToken cancellationToken);
    Task<IReadOnlyList<WatchlistItem>> GetAllByUserId(UserId userId, CancellationToken cancellationToken);
    Task<Option<WatchlistItem>> GetByIdAndUserId(WatchlistItemId watchlistItemId, UserId userId, CancellationToken cancellationToken);
    Task<Option<WatchlistItem>> GetById(WatchlistItemId watchlistItemId, CancellationToken cancellationToken);
    Task<Option<IReadOnlyList<WatchlistItem>>> GetPublicByUsername(string username, CancellationToken cancellationToken);
}