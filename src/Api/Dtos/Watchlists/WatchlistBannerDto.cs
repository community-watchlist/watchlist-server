using Domain.Watchlists.Banner;

namespace Api.Dtos.Watchlists;

public record WatchlistBannerDto(
    Guid Id,
    Guid WatchlistId,
    string OriginalFileName,
    string FileUrl)
{
    public static WatchlistBannerDto FromDomainModel(WatchlistBanner banner)
        => new(
            Id: banner.Id.Value,
            WatchlistId: banner.WatchlistId.Value,
            OriginalFileName: banner.OriginalFileName,
            FileUrl: banner.FileUrl);

    public record UpdateWatchlistBannerDto(
        string OriginalFileName,
        string FileUrl);
}