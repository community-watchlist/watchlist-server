using Application.Common.Interfaces.Repositories.Watchlists;
using Application.Watchlists.Exceptions;
using Domain.Watchlists;
using FluentValidation;
using LanguageExt;
using MediatR;

namespace Application.Watchlists.Commands;

public record UpdateWatchlistCommand : IRequest<Either<WatchlistException, Watchlist>>
{
    public required Guid WatchlistId { get; init; }
    public required bool IsPublic { get; init; }
}

public class UpdateWatchlistCommandHandler(IWatchlistRepository watchlistRepository)
    : IRequestHandler<UpdateWatchlistCommand, Either<WatchlistException, Watchlist>>
{
    public async Task<Either<WatchlistException, Watchlist>> Handle(
        UpdateWatchlistCommand request,
        CancellationToken cancellationToken)
    {
        var watchlistId = new WatchlistId(request.WatchlistId);

        var existingWatchlist = await watchlistRepository.GetById(watchlistId, cancellationToken);
        return await existingWatchlist.MatchAsync(
            watchlist => UpdateEntity(watchlist, request.IsPublic, cancellationToken),
            () => new WatchlistNotFoundException(watchlistId));
    }

    private async Task<Either<WatchlistException, Watchlist>> UpdateEntity(
        Watchlist watchlist,
        bool isPublic,
        CancellationToken cancellationToken)
    {
        try
        {
            watchlist.Update(isPublic);

            await watchlistRepository.Update(watchlist, cancellationToken);
            await watchlistRepository.SaveChanges(cancellationToken);

            return watchlist;
        }
        catch (Exception exception)
        {
            return new WatchlistUnhandledException(watchlist.Id, exception);
        }
    }
}