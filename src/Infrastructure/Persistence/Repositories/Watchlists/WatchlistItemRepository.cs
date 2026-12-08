using Application.Common.Interfaces.Queries.Watchlists;
using Application.Common.Interfaces.Repositories.Watchlists;
using Domain.Titles;
using Domain.Users;
using Domain.Watchlists;
using Domain.Watchlists.Items;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.Watchlists;

public class WatchlistItemRepository(ApplicationDbContext context) : IWatchlistItemQueries, IWatchlistItemRepository
{
    public async Task<IReadOnlyList<WatchlistItem>> GetAllByWatchlistId(
        WatchlistId watchlistId,
        CancellationToken cancellationToken)
    {
        var query = context.WatchlistItems
            .AsNoTracking()
            .Include(x => x.Title)
            .Where(x => x.WatchlistId == watchlistId)
            .OrderBy(x =>
                x.Status == WatchlistItemStatus.Watching ? 1 :
                x.Status == WatchlistItemStatus.Planned ? 2 :
                x.Status == WatchlistItemStatus.OnHold ? 3 :
                x.Status == WatchlistItemStatus.Completed ? 4 :
                x.Status == WatchlistItemStatus.Dropped ? 5 : 6)
            .ThenBy(x => x.Title.OriginalTitle)
            .ToListAsync(cancellationToken);
        
        return await query;
    }
    
    public async Task<IReadOnlyList<WatchlistItem>> GetAllByUserId(
        UserId userId,
        CancellationToken cancellationToken)
    {
        return await context.WatchlistItems
            .AsNoTracking()
            .Include(x => x.Title)
            .Where(x => x.Watchlist.UserId == userId)
            .OrderBy(x =>
                x.Status == WatchlistItemStatus.Watching ? 1 :
                x.Status == WatchlistItemStatus.Planned ? 2 :
                x.Status == WatchlistItemStatus.OnHold ? 3 :
                x.Status == WatchlistItemStatus.Completed ? 4 :
                x.Status == WatchlistItemStatus.Dropped ? 5 : 6)
            .ThenBy(x => x.Title.OriginalTitle)
            .ToListAsync(cancellationToken);
    }
    
    public async Task<Option<WatchlistItem>> GetByIdAndUserId(
        WatchlistItemId id,
        UserId userId,
        CancellationToken cancellationToken)
    {
        var entity = await context.WatchlistItems
            .AsNoTracking()
            .Include(x => x.Title)
            .FirstOrDefaultAsync(
                x => x.Id == id && x.Watchlist.UserId == userId,
                cancellationToken);

        return entity ?? Option<WatchlistItem>.None;
    }
    
    public async Task<Option<IReadOnlyList<WatchlistItem>>> GetPublicByUsername(
        string username,
        CancellationToken cancellationToken)
    {
        var watchlist = await context.Watchlists
            .AsNoTracking()
            .FirstOrDefaultAsync(
                w => w.IsPublic && w.User != null && w.User.Username == username,
                cancellationToken);

        if (watchlist is null)
        {
            return Option<IReadOnlyList<WatchlistItem>>.None;
        }

        var items = await GetAllByWatchlistId(watchlist.Id, cancellationToken);
        return Option<IReadOnlyList<WatchlistItem>>.Some(items);
    }
    
    public async Task<Option<WatchlistItem>> GetById(
        WatchlistItemId id, 
        CancellationToken cancellationToken)
    {
        var entity = await context.WatchlistItems
            .AsNoTracking()
            .Include(x => x.Title)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<WatchlistItem>.None;
    }

    public async Task<Option<WatchlistItem>> GetByWatchlistAndTitle(
        WatchlistId watchlistId,
        TitleId titleId,
        CancellationToken cancellationToken)
    {
        var entity = await context.WatchlistItems
            .FirstOrDefaultAsync(
                x => x.WatchlistId == watchlistId && x.TitleId == titleId,
                cancellationToken);

        return entity ?? Option<WatchlistItem>.None;
    }
    
    public async Task<WatchlistItem> Add(WatchlistItem watchlistItem, CancellationToken cancellationToken)
    {
        await context.WatchlistItems.AddAsync(watchlistItem, cancellationToken);
        return watchlistItem;
    }

    public async Task<WatchlistItem> Update(WatchlistItem watchlistItem, CancellationToken cancellationToken)
    {
        context.WatchlistItems.Update(watchlistItem);
        return watchlistItem;
    }

    public async Task Delete(WatchlistItem watchlistItem, CancellationToken cancellationToken)
    {
        context.WatchlistItems.Remove(watchlistItem);
    }

    public async Task SaveChanges(CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);  
    }
}