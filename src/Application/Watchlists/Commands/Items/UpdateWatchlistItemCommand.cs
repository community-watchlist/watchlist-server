using Application.Common.Interfaces.Repositories.Watchlists;
using Application.Watchlists.Exceptions;
using Domain.Watchlists;
using Domain.Watchlists.Items;
using Domain.Watchlists.Items.Attributes;
using LanguageExt;
using MediatR;

namespace Application.Watchlists.Commands.Items;

public record UpdateWatchlistItemCommand : IRequest<Either<WatchlistException, WatchlistItem>>
{
    public required Guid WatchlistItemId { get; init; }
    public required string Status { get; init; }
    public int? Progress { get; init; }
    public string? Tags { get; init; }
    public string? Notes { get; init; }
    public DateTime? StartedAt { get; init; }
    public DateTime? FinishedAt { get; init; }
}

public class UpdateWatchlistItemCommandHandler(IWatchlistItemRepository watchlistItemRepository)
    : IRequestHandler<UpdateWatchlistItemCommand, Either<WatchlistException, WatchlistItem>>
{
    public async Task<Either<WatchlistException, WatchlistItem>> Handle(
        UpdateWatchlistItemCommand request,
        CancellationToken cancellationToken)
    {
        var itemId = new WatchlistItemId(request.WatchlistItemId);

        var existingItem = await watchlistItemRepository.GetById(itemId, cancellationToken);
        return await existingItem.MatchAsync(
            item => UpdateEntity(item, request, cancellationToken),
            () => new WatchlistItemNotFoundException(WatchlistId.Empty(), itemId));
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