using Application.Common.Interfaces.Repositories.Users;
using Application.Users.Exceptions;
using Domain.Users;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Users.Commands;

public record UpdateUserRoleCommand : IRequest<Either<UserException, User>>
{
    public required Guid CurrentUserId { get; init; }
    public required Guid UserId { get; init; }
    public required string Role { get; init; }
}

public class UpdateUserRoleCommandHandler(IUserRepository userRepository)
    : IRequestHandler<UpdateUserRoleCommand, Either<UserException, User>>
{
    public async Task<Either<UserException, User>> Handle(
        UpdateUserRoleCommand request,
        CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);

        var existingUser = await userRepository.GetById(userId, cancellationToken);
        return await existingUser.MatchAsync(
            u => CheckNotSelfUpdate(u.Id, request.CurrentUserId)
                .BindAsync(_ => UpdateRole(u, request.Role, cancellationToken)),
            () => new UserNotFoundException(userId));
    }

    private static Either<UserException, Unit> CheckNotSelfUpdate(
        UserId targetUserId,
        Guid currentUserId)
    {
        return targetUserId.Value == currentUserId
            ? new CannotChangeOwnRoleException(targetUserId)
            : Unit.Default;
    }

    private async Task<Either<UserException, User>> UpdateRole(
        User user,
        string roleValue,
        CancellationToken cancellationToken)
    {
        try
        {
            var role = UserRole.From(roleValue);
            user.UpdateRole(role);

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