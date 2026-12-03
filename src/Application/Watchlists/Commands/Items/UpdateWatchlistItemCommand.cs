using Application.Common.Interfaces.Repositories.Watchlists;
using Application.Watchlists.Exceptions;
using Domain.Users;
using Domain.Watchlists;
using Domain.Watchlists.Items;
using Domain.Watchlists.Items.Attributes;
using LanguageExt;
using MediatR;

namespace Application.Watchlists.Commands.Items;

public record UpdateWatchlistItemCommand : IRequest<Either<WatchlistException, WatchlistItem>>
{
    public required Guid UserId { get; init; }
    public required Guid WatchlistItemId { get; init; }
    public required string Status { get; init; }
    public int? Progress { get; init; }
    public string? Tags { get; init; }
    public string? Notes { get; init; }
    public DateTime? StartedAt { get; init; }
    public DateTime? FinishedAt { get; init; }
}

public class UpdateWatchlistItemCommandHandler(
    IWatchlistItemRepository watchlistItemRepository,
    IWatchlistRepository watchlistRepository
    )
    : IRequestHandler<UpdateWatchlistItemCommand, Either<WatchlistException, WatchlistItem>>
{
    public async Task<Either<WatchlistException, WatchlistItem>> Handle(
        UpdateWatchlistItemCommand request,
        CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);
        var itemId = new WatchlistItemId(request.WatchlistItemId);

        var existingItem = await watchlistRepository.GetByUserId(userId, cancellationToken);
        return await existingItem.MatchAsync(
            watchlist => FindAndUpdateItem(watchlist.Id, itemId, request, cancellationToken),
            () => new WatchlistItemNotFoundException(WatchlistId.Empty(), itemId));
    }
    
    private async Task<Either<WatchlistException, WatchlistItem>> FindAndUpdateItem(
        WatchlistId watchlistId,
        WatchlistItemId itemId,
        UpdateWatchlistItemCommand request,
        CancellationToken cancellationToken)
    {
        var existingItem = await watchlistItemRepository.GetById(itemId, cancellationToken);

        return await existingItem.MatchAsync(
            item => item.WatchlistId == watchlistId
                ? UpdateEntity(item, request, cancellationToken)
                : Task.FromResult<Either<WatchlistException, WatchlistItem>>(
                    new WatchlistItemNotFoundException(watchlistId, itemId)),
            () => new WatchlistItemNotFoundException(watchlistId, itemId));
    }

    private async Task<Either<WatchlistException, WatchlistItem>> UpdateEntity(
        WatchlistItem item,
        UpdateWatchlistItemCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var status = WatchlistItemStatus.From(request.Status);
            var attributes = WatchlistItemAttributes.New(request.StartedAt, request.FinishedAt);

            item.Update(
                status,
                request.Progress,
                request.Tags?.Trim(),
                request.Notes?.Trim(),
                attributes);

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