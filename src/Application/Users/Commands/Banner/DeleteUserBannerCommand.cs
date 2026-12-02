using Application.Common.Interfaces.Repositories.Users;
using Application.Users.Exceptions;
using Domain.Users;
using Domain.Users.Banner;
using LanguageExt;
using MediatR;

namespace Application.Users.Commands.Banner;

public record DeleteUserBannerCommand : IRequest<Either<UserException, UserBanner>>
{
    public required Guid UserId { get; init; }
}

public class DeleteUserBannerCommandHandler(IUserBannerRepository userBannerRepository)
    : IRequestHandler<DeleteUserBannerCommand, Either<UserException, UserBanner>>
{
    public async Task<Either<UserException, UserBanner>> Handle(
        DeleteUserBannerCommand request,
        CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);

        var existingBanner = await userBannerRepository.GetByUserId(userId, cancellationToken);
        return await existingBanner.MatchAsync(
            banner => DeleteEntity(banner, cancellationToken),
            () => new UserBannerNotFoundException(userId));
    }

    private async Task<Either<UserException, UserBanner>> DeleteEntity(
        UserBanner banner,
        CancellationToken cancellationToken)
    {
        try
        {
            await userBannerRepository.Delete(banner, cancellationToken);
            await userBannerRepository.SaveChanges(cancellationToken);

            return banner;
        }
        catch (Exception exception)
        {
            return new UserUnhandledException(banner.UserId, exception);
        }
    }
}