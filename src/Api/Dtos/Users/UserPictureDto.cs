using Domain.Users.Picture;

namespace Api.Dtos.Users;

public record UserPictureDto(
    Guid Id,
    string OriginalFileName,
    string FileUrl)
{
    public static UserPictureDto FromDomainModel(UserPicture picture)
        => new(
            Id: picture.Id.Value,
            OriginalFileName: picture.OriginalFileName,
            FileUrl: picture.FileUrl);
    
    public record UpdateUserPictureDto(
        string OriginalFileName,
        string FileUrl);
}