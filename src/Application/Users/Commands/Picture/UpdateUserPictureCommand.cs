using Application.Common.Interfaces.Repositories.Users;
using Application.Users.Exceptions;
using Domain.Users;
using Domain.Users.Picture;
using LanguageExt;
using MediatR;

namespace Application.Users.Commands.Picture;

public record UpdateUserPictureCommand : IRequest<Either<UserException, UserPicture>>
{
    public required Guid UserId { get; init; }
    public required string OriginalFileName { get; init; }
    public required string FileUrl { get; init; }
}

public class UpdateUserPictureCommandHandler(
    IUserPictureRepository userPictureRepository,
    IUserRepository userRepository)
    : IRequestHandler<UpdateUserPictureCommand, Either<UserException, UserPicture>>
{
    public async Task<Either<UserException, UserPicture>> Handle(
        UpdateUserPictureCommand request,
        CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);

        var existingUser = await userRepository.GetById(userId, cancellationToken);
        return await existingUser.MatchAsync(
            user => UpsertEntity(user.Id, request, cancellationToken),
            () => new UserNotFoundException(userId));
    }

    private async Task<Either<UserException, UserPicture>> UpsertEntity(
        UserId userId,
        UpdateUserPictureCommand request,
        CancellationToken cancellationToken)
    {
        var existingPicture = await userPictureRepository.GetByUserId(userId, cancellationToken);

        return await existingPicture.MatchAsync(
            picture => UpdateExisting(picture, userId, request, cancellationToken),
            () => CreateNew(userId, request, cancellationToken));
    }

    private async Task<Either<UserException, UserPicture>> UpdateExisting(
        UserPicture picture,
        UserId userId,
        UpdateUserPictureCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            picture.Update(
                userId,
                request.OriginalFileName.Trim(),
                request.FileUrl.Trim());

            await userPictureRepository.Update(picture, cancellationToken);
            await userPictureRepository.SaveChanges(cancellationToken);

            return picture;
        }
        catch (Exception exception)
        {
            return new UserUnhandledException(userId, exception);
        }
    }

    private async Task<Either<UserException, UserPicture>> CreateNew(
        UserId userId,
        UpdateUserPictureCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var picture = UserPicture.New(
                UserPictureId.New(),
                userId,
                request.OriginalFileName.Trim(),
                request.FileUrl.Trim());

            await userPictureRepository.Add(picture, cancellationToken);
            await userPictureRepository.SaveChanges(cancellationToken);

            return picture;
        }
        catch (Exception exception)
        {
            return new UserUnhandledException(userId, exception);
        }
    }
}