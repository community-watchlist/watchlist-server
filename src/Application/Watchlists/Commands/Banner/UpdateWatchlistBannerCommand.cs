using Application.Common.Interfaces.Repositories.Watchlists;
using Application.Watchlists.Exceptions;
using Domain.Watchlists;
using Domain.Watchlists.Banner;
using LanguageExt;
using MediatR;

namespace Application.Watchlists.Commands.Banner;

public record UpdateWatchlistBannerCommand : IRequest<Either<WatchlistException, WatchlistBanner>>
{
    public required Guid WatchlistId { get; init; }
    public required string OriginalFileName { get; init; }
    public required string FileUrl { get; init; }
}

public class UpdateWatchlistBannerCommandHandler(
    IWatchlistBannerRepository watchlistBannerRepository,
    IWatchlistRepository watchlistRepository)
    : IRequestHandler<UpdateWatchlistBannerCommand, Either<WatchlistException, WatchlistBanner>>
{
    public async Task<Either<WatchlistException, WatchlistBanner>> Handle(
        UpdateWatchlistBannerCommand request,
        CancellationToken cancellationToken)
    {
        var watchlistId = new WatchlistId(request.WatchlistId);

        var existingWatchlist = await watchlistRepository.GetById(watchlistId, cancellationToken);
        return await existingWatchlist.MatchAsync(
            watchlist => UpsertEntity(watchlist.Id, request, cancellationToken),
            () => new WatchlistNotFoundException(watchlistId));
    }

    private async Task<Either<WatchlistException, WatchlistBanner>> UpsertEntity(
        WatchlistId watchlistId,
        UpdateWatchlistBannerCommand request,
        CancellationToken cancellationToken)
    {
        var existingBanner = await watchlistBannerRepository.GetByWatchlistId(watchlistId, cancellationToken);

        return await existingBanner.MatchAsync(
            banner => UpdateExisting(banner, watchlistId, request, cancellationToken),
            () => CreateNew(watchlistId, request, cancellationToken));
    }

    private async Task<Either<WatchlistException, WatchlistBanner>> UpdateExisting(
        WatchlistBanner banner,
        WatchlistId watchlistId,
        UpdateWatchlistBannerCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            banner.Update(
                request.OriginalFileName.Trim(),
                request.FileUrl.Trim());

            await watchlistBannerRepository.Update(banner, cancellationToken);
            await watchlistBannerRepository.SaveChanges(cancellationToken);

            return banner;
        }
        catch (Exception exception)
        {
            return new WatchlistUnhandledException(watchlistId, exception);
        }
    }

    private async Task<Either<WatchlistException, WatchlistBanner>> CreateNew(
        WatchlistId watchlistId,
        UpdateWatchlistBannerCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var banner = WatchlistBanner.New(
                WatchlistBannerId.New(),
                watchlistId,
                request.OriginalFileName.Trim(),
                request.FileUrl.Trim());

            await watchlistBannerRepository.Add(banner, cancellationToken);
            await watchlistBannerRepository.SaveChanges(cancellationToken);

            return banner;
        }
        catch (Exception exception)
        {
            return new WatchlistUnhandledException(watchlistId, exception);
        }
    }
}