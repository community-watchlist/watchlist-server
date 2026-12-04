using Application.Common.Interfaces.Repositories.Watchlists;
using Application.Watchlists.Exceptions;
using Domain.Users;
using Domain.Watchlists;
using Domain.Watchlists.Items;
using LanguageExt;
using MediatR;

namespace Application.Watchlists.Commands.Items;

public record DeleteWatchlistItemCommand : IRequest<Either<WatchlistException, WatchlistItem>>
{
    public required Guid UserId { get; init; }
    public required Guid WatchlistItemId { get; init; }
}

public class DeleteWatchlistItemCommandHandler(
    IWatchlistItemRepository watchlistItemRepository,
    IWatchlistRepository watchlistRepository)
    : IRequestHandler<DeleteWatchlistItemCommand, Either<WatchlistException, WatchlistItem>>
{
    public async Task<Either<WatchlistException, WatchlistItem>> Handle(
        DeleteWatchlistItemCommand request,
        CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);
        var itemId = new WatchlistItemId(request.WatchlistItemId);

        var existingItem = await watchlistRepository.GetByUserId(userId, cancellationToken);
        return await existingItem.MatchAsync(
            watchlist => FindAndDeleteItem(watchlist.Id, itemId, cancellationToken),
            () => new WatchlistUnhandledException(WatchlistId.Empty()));
    }

    private async Task<Either<WatchlistException, WatchlistItem>> FindAndDeleteItem(
        WatchlistId watchlistId,
        WatchlistItemId itemId,
        CancellationToken cancellationToken)
    {
        var existingItem = await watchlistItemRepository.GetById(itemId, cancellationToken);

        return await existingItem.MatchAsync(
            item => item.WatchlistId == watchlistId
                ? DeleteEntity(item, cancellationToken)
                : Task.FromResult<Either<WatchlistException, WatchlistItem>>(
                    new WatchlistItemNotFoundException(watchlistId, itemId)),
            () => new WatchlistItemNotFoundException(watchlistId, itemId));
    }
    
    private async Task<Either<WatchlistException, WatchlistItem>> DeleteEntity(
        WatchlistItem item,
        CancellationToken cancellationToken)
    {
        try
        {
            item.SoftDelete();

            await watchlistItemRepository.Update(item, cancellationToken);
            await watchlistItemRepository.SaveChanges(cancellationToken);

            return item;
        }
        catch (Exception exception)
        {
            return new WatchlistUnhandledException(item.WatchlistId, exception);
        }
    }
}