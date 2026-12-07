using Application.Common.Interfaces.Repositories.Users;
using Application.Users.Exceptions;
using Domain.Users;
using Domain.Users.Picture;
using LanguageExt;
using MediatR;

namespace Application.Users.Commands.Picture;

public record DeleteUserPictureCommand : IRequest<Either<UserException, UserPicture>>
{
    public required Guid UserId { get; init; }
}

public class DeleteUsePictureCommandHandler(
    IUserPictureRepository userPictureRepository) 
    : IRequestHandler<DeleteUserPictureCommand, Either<UserException, UserPicture>>
{
    public async Task<Either<UserException, UserPicture>> Handle(
        DeleteUserPictureCommand request, 
        CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);
        
        var existingPicture = await userPictureRepository.GetByUserId(userId, cancellationToken);
        return await existingPicture.MatchAsync(
            picture => DeleteEntity(picture, cancellationToken),
            () => new UserPictureNotFoundException(userId));
    }
    
    private async Task<Either<UserException, UserPicture>> DeleteEntity(
        UserPicture picture, 
        CancellationToken cancellationToken)
    {
        try
        {
            await userPictureRepository.Delete(picture, cancellationToken);
            await userPictureRepository.SaveChanges(cancellationToken);

            return picture;
        }
        catch (Exception exception)
        {
            return new UserUnhandledException(picture.UserId, exception);
        }
    }
}