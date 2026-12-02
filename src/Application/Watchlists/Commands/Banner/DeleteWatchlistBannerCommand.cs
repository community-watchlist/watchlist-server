using Application.Common.Interfaces.Repositories.Watchlists;
using Application.Watchlists.Exceptions;
using Domain.Watchlists;
using Domain.Watchlists.Banner;
using LanguageExt;
using MediatR;

namespace Application.Watchlists.Commands.Banner;

public record DeleteWatchlistBannerCommand : IRequest<Either<WatchlistException, WatchlistBanner>>
{
    public required Guid WatchlistId { get; init; }
}

public class DeleteWatchlistBannerCommandHandler(
    IWatchlistBannerRepository watchlistBannerRepository)
    : IRequestHandler<DeleteWatchlistBannerCommand, Either<WatchlistException, WatchlistBanner>>
{
    public async Task<Either<WatchlistException, WatchlistBanner>> Handle(
        DeleteWatchlistBannerCommand request,
        CancellationToken cancellationToken)
    {
        var watchlistId = new WatchlistId(request.WatchlistId);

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