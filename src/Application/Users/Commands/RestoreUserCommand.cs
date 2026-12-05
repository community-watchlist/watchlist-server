using Application.Common.Interfaces.Repositories.Users;
using Application.Users.Exceptions;
using Domain.Users;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Users.Commands;

public record RestoreUserCommand : IRequest<Either<UserException, User>>
{
    public required Guid UserId { get; init; }
}

public class RestoreUserCommandHandler(IUserRepository userRepository)
    : IRequestHandler<RestoreUserCommand, Either<UserException, User>>
{
    public async Task<Either<UserException, User>> Handle(
        RestoreUserCommand request,
        CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);

        var existingUser = await userRepository.GetByIdForAdmin(userId, cancellationToken);
        return await existingUser.MatchAsync(
            u => CheckUserIsDeleted(u)
                .BindAsync(_ => RestoreEntity(u, cancellationToken)),
            () => new UserNotFoundException(userId));
    }

    private static Either<UserException, Unit> CheckUserIsDeleted(User user)
    {
        return user.DeletedAt is null
            ? new UserIsNotDeletedException(user.Id)
            : Unit.Default;
    }
    
    private async Task<Either<UserException, User>> RestoreEntity(
        User user,
        CancellationToken cancellationToken)
    {
        try
        {
            user.Restore();

            await userRepository.Update(user, cancellationToken);
            await userRepository.SaveChanges(cancellationToken);

            return user;
        }
        catch (Exception exception)
        {
            return new UserUnhandledException(user.Id, exception);
        }
    }
}