using Application.Common.Interfaces.Queries.Watchlists;
using Application.Common.Interfaces.Repositories.Titles;
using Application.Common.Interfaces.Repositories.Watchlists;
using Application.Watchlists.Exceptions;
using Domain.Titles;
using Domain.Users;
using Domain.Watchlists;
using Domain.Watchlists.Items;
using Domain.Watchlists.Items.Attributes;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Watchlists.Commands.Items;

public record CreateWatchlistItemCommand : IRequest<Either<WatchlistException, WatchlistItem>>
{
    public required Guid UserId { get; init; }
    public required Guid TitleId { get; init; }
    public required string Status { get; init; }
    public int? Progress { get; init; }
    public string? Tags { get; init; }
    public string? Notes { get; init; }
    public DateTime? StartedAt { get; init; }
    public DateTime? FinishedAt { get; init; }
}

public class CreateWatchlistItemCommandHandler(
    IWatchlistItemRepository watchlistItemRepository,
    IWatchlistItemQueries watchlistItemQueries,
    IWatchlistRepository watchlistRepository,
    ITitleRepository titleRepository)
    : IRequestHandler<CreateWatchlistItemCommand, Either<WatchlistException, WatchlistItem>>
{
    public async Task<Either<WatchlistException, WatchlistItem>> Handle(
        CreateWatchlistItemCommand request,
        CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);
        var titleId = new TitleId(request.TitleId);

        var existingWatchlist = await watchlistRepository.GetByUserId(userId, cancellationToken);
        return await existingWatchlist.MatchAsync(
            watchlist => CheckTitleExists(watchlist.Id, titleId, cancellationToken)
                .BindAsync(_ => CheckDuplicate(watchlist.Id, titleId, cancellationToken))
                .BindAsync(_ => CreateEntity(watchlist.Id, titleId, request, cancellationToken))
                .BindAsync(item => LoadCreatedItem(watchlist.Id, item.Id, cancellationToken)),
            () => new WatchlistUnhandledException(WatchlistId.Empty()));
    }

    private async Task<Either<WatchlistException, Unit>> CheckTitleExists(
        WatchlistId watchlistId,
        TitleId titleId,
        CancellationToken cancellationToken)
    {
        var title = await titleRepository.GetById(titleId, null, cancellationToken);

        return title.Match<Either<WatchlistException, Unit>>(
            _ => Unit.Default,
            () => new WatchlistTitleNotFoundException(watchlistId, titleId));
    }

    private async Task<Either<WatchlistException, Unit>> CheckDuplicate(
        WatchlistId watchlistId,
        TitleId titleId,
        CancellationToken cancellationToken)
    {
        var existingItem = await watchlistItemRepository.GetByWatchlistAndTitle(
            watchlistId,
            titleId,
            cancellationToken);

        return existingItem.Match<Either<WatchlistException, Unit>>(
            _ => new WatchlistItemAlreadyExistsException(watchlistId, titleId),
            () => Unit.Default);
    }

    private async Task<Either<WatchlistException, WatchlistItem>> CreateEntity(
        WatchlistId watchlistId,
        TitleId titleId,
        CreateWatchlistItemCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var status = WatchlistItemStatus.From(request.Status);
            var attributes = WatchlistItemAttributes.New(request.StartedAt, request.FinishedAt);

            var item = WatchlistItem.New(
                WatchlistItemId.New(),
                watchlistId,
                titleId,
                status,
                request.Progress,
                request.Tags?.Trim(),
                request.Notes?.Trim(),
                attributes);

            await watchlistItemRepository.Add(item, cancellationToken);
            await watchlistItemRepository.SaveChanges(cancellationToken);

            return item;
        }
        catch (Exception exception)
        {
            return new WatchlistUnhandledException(watchlistId, exception);
        }
    }

    private async Task<Either<WatchlistException, WatchlistItem>> LoadCreatedItem(
        WatchlistId watchlistId,
        WatchlistItemId itemId,
        CancellationToken cancellationToken)
    {
        var item = await watchlistItemQueries.GetById(itemId, cancellationToken);

        return item.Match<Either<WatchlistException, WatchlistItem>>(
            i => i,
            () => new WatchlistItemNotFoundException(watchlistId, itemId));
    }
}