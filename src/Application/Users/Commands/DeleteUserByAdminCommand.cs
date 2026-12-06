using Application.Common.Interfaces.Repositories.Users;
using Application.Users.Exceptions;
using Domain.Users;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Users.Commands;

public record DeleteUserByAdminCommand : IRequest<Either<UserException, User>>
{
    public required Guid CurrentUserId { get; init; }
    public required Guid UserId { get; init; }
}

public class DeleteUserByAdminCommandHandler(IUserRepository userRepository)
    : IRequestHandler<DeleteUserByAdminCommand, Either<UserException, User>>
{
    public async Task<Either<UserException, User>> Handle(
        DeleteUserByAdminCommand request,
        CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);

        var existingUser = await userRepository.GetById(userId, cancellationToken);
        return await existingUser.MatchAsync(
            u => CheckNotSelfDelete(u.Id, request.CurrentUserId)
                .BindAsync(_ => DeleteEntity(u, cancellationToken)),
            () => new UserNotFoundException(userId));
    }

    private static Either<UserException, Unit> CheckNotSelfDelete(
        UserId targetUserId,
        Guid currentUserId)
    {
        return targetUserId.Value == currentUserId
            ? new CannotDeleteOwnAccountException(targetUserId)
            : Unit.Default;
    }

    private async Task<Either<UserException, User>> DeleteEntity(
        User user,
        CancellationToken cancellationToken)
    {
        try
        {
            user.SoftDelete();
        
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