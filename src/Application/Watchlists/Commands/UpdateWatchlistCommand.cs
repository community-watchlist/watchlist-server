using Application.Common.Interfaces.Repositories.Watchlists;
using Application.Watchlists.Exceptions;
using Domain.Users;
using Domain.Watchlists;
using LanguageExt;
using MediatR;

namespace Application.Watchlists.Commands;

public record UpdateWatchlistCommand : IRequest<Either<WatchlistException, Watchlist>>
{
    public required Guid UserId { get; init; }
    public required bool IsPublic { get; init; }
}

public class UpdateWatchlistCommandHandler(IWatchlistRepository watchlistRepository)
    : IRequestHandler<UpdateWatchlistCommand, Either<WatchlistException, Watchlist>>
{
    public async Task<Either<WatchlistException, Watchlist>> Handle(
        UpdateWatchlistCommand request,
        CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);

        var existingWatchlist = await watchlistRepository.GetByUserId(userId, cancellationToken);
        return await existingWatchlist.MatchAsync(
            watchlist => UpdateEntity(watchlist, request, cancellationToken),
            () => new WatchlistUnhandledException(WatchlistId.Empty()));
    }

    private async Task<Either<WatchlistException, Watchlist>> UpdateEntity(
        Watchlist watchlist,
        UpdateWatchlistCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            watchlist.Update(request.IsPublic);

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