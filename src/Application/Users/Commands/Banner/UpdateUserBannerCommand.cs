using Application.Common.Interfaces.Repositories.Users;
using Application.Users.Exceptions;
using Domain.Users;
using Domain.Users.Banner;
using LanguageExt;
using MediatR;

namespace Application.Users.Commands.Banner;

public record UpdateUserBannerCommand : IRequest<Either<UserException, UserBanner>>
{
    public required Guid UserId { get; init; }
    public required string OriginalFileName { get; init; }
    public required string FileUrl { get; init; }
}

public class UpdateUserBannerCommandHandler(
    IUserBannerRepository userBannerRepository,
    IUserRepository userRepository)
    : IRequestHandler<UpdateUserBannerCommand, Either<UserException, UserBanner>>
{
    public async Task<Either<UserException, UserBanner>> Handle(
        UpdateUserBannerCommand request,
        CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);

        var existingUser = await userRepository.GetById(userId, cancellationToken);
        return await existingUser.MatchAsync(
            user => UpsertEntity(user.Id, request, cancellationToken),
            () => new UserNotFoundException(userId));
    }

    private async Task<Either<UserException, UserBanner>> UpsertEntity(
        UserId userId,
        UpdateUserBannerCommand request,
        CancellationToken cancellationToken)
    {
        var existingBanner = await userBannerRepository.GetByUserId(userId, cancellationToken);

        return await existingBanner.MatchAsync(
            banner => UpdateExisting(banner, userId, request, cancellationToken),
            () => CreateNew(userId, request, cancellationToken));
    }

    private async Task<Either<UserException, UserBanner>> UpdateExisting(
        UserBanner banner,
        UserId userId,
        UpdateUserBannerCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            banner.Update(
                userId,
                request.OriginalFileName.Trim(),
                request.FileUrl.Trim());

            await userBannerRepository.Update(banner, cancellationToken);
            await userBannerRepository.SaveChanges(cancellationToken);

            return banner;
        }
        catch (Exception exception)
        {
            return new UserUnhandledException(userId, exception);
        }
    }

    private async Task<Either<UserException, UserBanner>> CreateNew(
        UserId userId,
        UpdateUserBannerCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var banner = UserBanner.New(
                UserBannerId.New(),
                userId,
                request.OriginalFileName.Trim(),
                request.FileUrl.Trim());

            await userBannerRepository.Add(banner, cancellationToken);
            await userBannerRepository.SaveChanges(cancellationToken);

            return banner;
        }
        catch (Exception exception)
        {
            return new UserUnhandledException(userId, exception);
        }
    }
}