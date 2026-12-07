using Application.Common.Interfaces.Repositories.Watchlists;
using Application.Watchlists.Exceptions;
using Domain.Users;
using Domain.Watchlists;
using Domain.Watchlists.Banner;
using LanguageExt;
using MediatR;

namespace Application.Watchlists.Commands.Banner;

public record DeleteWatchlistBannerCommand : IRequest<Either<WatchlistException, WatchlistBanner>>
{
    public required Guid UserId { get; init; }
}

public class DeleteWatchlistBannerCommandHandler(
    IWatchlistBannerRepository watchlistBannerRepository,
    IWatchlistRepository watchlistRepository)
    : IRequestHandler<DeleteWatchlistBannerCommand, Either<WatchlistException, WatchlistBanner>>
{
    public async Task<Either<WatchlistException, WatchlistBanner>> Handle(
        DeleteWatchlistBannerCommand request,
        CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);

        var existingWatchlist = await watchlistRepository.GetByUserId(userId, cancellationToken);
        return await existingWatchlist.MatchAsync(
            watchlist => DeleteForWatchlist(watchlist.Id, cancellationToken),
            () => new WatchlistUnhandledException(WatchlistId.Empty()));
    }

    private async Task<Either<WatchlistException, WatchlistBanner>> DeleteForWatchlist(WatchlistId watchlistId,
        CancellationToken cancellationToken)
    {
        var existingBanner = await watchlistBannerRepository.GetByWatchlistId(watchlistId, cancellationToken);
        return await existingBanner.MatchAsync(
            banner => DeleteEntity(banner, cancellationToken),
            () => new WatchlistBannerNotFoundException(watchlistId));
    }

    private async Task<Either<WatchlistException, WatchlistBanner>> DeleteEntity(
        WatchlistBanner banner,
        CancellationToken cancellationToken)
    {
        try
        {
            await watchlistBannerRepository.Delete(banner, cancellationToken);
            await watchlistBannerRepository.SaveChanges(cancellationToken);

            return banner;
        }
        catch (Exception exception)
        {
            return new WatchlistUnhandledException(banner.WatchlistId, exception);
        }
    }
}