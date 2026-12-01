using Application.Common.Interfaces.Repositories.Watchlists;
using Application.Watchlists.Exceptions;
using Domain.Watchlists;
using Domain.Watchlists.Items;
using LanguageExt;
using MediatR;

namespace Application.Watchlists.Commands.Items;

public record DeleteWatchlistItemCommand : IRequest<Either<WatchlistException, WatchlistItem>>
{
    public required Guid WatchlistItemId { get; init; }
}

public class DeleteWatchlistItemCommandHandler(IWatchlistItemRepository watchlistItemRepository)
    : IRequestHandler<DeleteWatchlistItemCommand, Either<WatchlistException, WatchlistItem>>
{
    public async Task<Either<WatchlistException, WatchlistItem>> Handle(
        DeleteWatchlistItemCommand request,
        CancellationToken cancellationToken)
    {
        var itemId = new WatchlistItemId(request.WatchlistItemId);

        var existingItem = await watchlistItemRepository.GetById(itemId, cancellationToken);
        return await existingItem.MatchAsync(
            item => DeleteEntity(item, cancellationToken),
            () => new WatchlistItemNotFoundException(WatchlistId.Empty(), itemId));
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