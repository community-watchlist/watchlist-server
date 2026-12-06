using Domain.Users;
using Domain.Users.Banner;
using Domain.Users.Picture;
namespace Tests.Data.Users;

public static class UsersMediaTestData
{
    //Pictures
    public static UserPicture FirstTestUserPicture(UserId userId) => UserPicture.New(
        id: UserPictureId.New(),
        userId: userId,
        originalFilename: "first-avatar.png",
        fileUrl: "https://cdn.example.com/avatars/first-avatar.png");

    public static UserPicture SecondTestUserPicture(UserId userId) => UserPicture.New(
        id: UserPictureId.New(),
        userId: userId,
        originalFilename: "second-avatar.jpg",
        fileUrl: "https://cdn.example.com/avatars/second-avatar.jpg");

    
    //Banners
    public static UserBanner FirstTestUserBanner(UserId userId) => UserBanner.New(
        id: UserBannerId.New(),
        userId: userId,
        originalFileName: "first-banner.jpg",
        fileUrl: "https://cdn.example.com/banners/first-banner.jpg");

    public static UserBanner SecondTestUserBanner(UserId userId) => UserBanner.New(
        id: UserBannerId.New(),
        userId: userId,
        originalFileName: "second-banner.png",
        fileUrl: "https://cdn.example.com/banners/second-banner.png");
}