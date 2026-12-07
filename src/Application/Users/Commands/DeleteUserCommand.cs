using Application.Common.Interfaces.Repositories.Users;
using Application.Users.Exceptions;
using Domain.Users;
using LanguageExt;
using MediatR;


namespace Application.Users.Commands;

public record DeleteUserCommand : IRequest<Either<UserException, User>>
{
    public required Guid UserId { get; init; }
}

public class DeleteUserCommandHandler(IUserRepository userRepository)
    : IRequestHandler<DeleteUserCommand, Either<UserException, User>>
{
    public async Task<Either<UserException, User>> Handle(
        DeleteUserCommand request, 
        CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);
        
        var existingUser = await userRepository.GetById(userId, cancellationToken);
        return await existingUser.MatchAsync(
            u => DeleteEntity(u, cancellationToken),
            () => new UserNotFoundException(userId));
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
        catch(Exception exception)
        {
            return new UserUnhandledException(user.Id, exception);
        }
    }
}