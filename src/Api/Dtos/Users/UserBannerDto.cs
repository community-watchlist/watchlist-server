using Domain.Users.Banner;

namespace Api.Dtos.Users;

public record UserBannerDto(
    Guid Id,
    string OriginalFileName,
    string FileUrl)
{
    public static UserBannerDto FromDomainModel(UserBanner banner)
        => new(
            Id: banner.Id.Value,
            OriginalFileName: banner.OriginalFileName,
            FileUrl: banner.FileUrl);
    
    public record UpdateUserBannerDto(
        string OriginalFileName,
        string FileUrl);
}