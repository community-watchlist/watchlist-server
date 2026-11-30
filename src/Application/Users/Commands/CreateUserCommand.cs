using Application.Common.Interfaces.Repositories.Users;
using Application.Common.Interfaces.Repositories.Watchlists;
using Application.Users.Exceptions;
using Domain.Languages;
using Domain.Users;
using Domain.Users.Attributes;
using Domain.Watchlists;
using LanguageExt;
using MediatR;

namespace Application.Users.Commands;

public record CreateUserCommand : IRequest<Either<UserException, User>>
{
    public required string ClerkId { get; init; }
    public required string Username { get; init; }
    public string? DisplayName { get; init; }
    public required string Email { get; init; }
    public string? Bio { get; init; }
}

public class CreateUserCommandHandler(
    IUserRepository userRepository,
    IWatchlistRepository watchlistRepository)
    : IRequestHandler<CreateUserCommand, Either<UserException, User>>
{
    public async Task<Either<UserException, User>> Handle(
        CreateUserCommand request,
        CancellationToken cancellationToken)
    {
        var existingByClerk = await userRepository.GetByClerkId(request.ClerkId, cancellationToken);
        if (existingByClerk.IsSome)
        {
            return new UserAlreadyExistsException(existingByClerk.First().Id, request.ClerkId);
        }

        var existingByUsername = await userRepository.GetByUsername(request.Username.Trim(), cancellationToken);
        return await existingByUsername.MatchAsync(
            u => new UserAlreadyExistsException(u.Id, request.Username),
            () => CreateEntity(request, cancellationToken));
    }

    private async Task<Either<UserException, User>> CreateEntity(
        CreateUserCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var userId = UserId.New();

            var user = User.New(
                userId,
                request.ClerkId,
                UserRole.User,
                request.Username.Trim(),
                request.DisplayName,
                request.Email.Trim(),
                request.Bio,
                null,
                null);

            var watchlist = Watchlist.New(WatchlistId.New(), userId);

            await userRepository.Add(user, cancellationToken);
            await watchlistRepository.Add(watchlist, cancellationToken);
            await userRepository.SaveChanges(cancellationToken);

            return user;
        }
        catch (Exception ex)
        {
            return new UserUnhandledException(UserId.Empty(), ex);
        }
    }
}