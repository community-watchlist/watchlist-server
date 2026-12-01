using Application.Common.Interfaces.Repositories.Users;
using Application.Common.Interfaces.Repositories.Watchlists;
using Application.Users.Exceptions;
using Domain.Languages;
using Domain.Users;
using Domain.Users.Attributes;
using Domain.Watchlists;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Users.Commands;

public record CreateUserCommand : IRequest<Either<UserException, User>>
{
    public required string ClerkId { get; init; }
    public required string Username { get; init; }
    public string? DisplayName { get; init; }
    public required string Email { get; init; }
    public string? Bio { get; init; }
    public string? LanguageCode { get; init; }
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
        return await CheckDuplicates(request.ClerkId, request.Username.Trim(), cancellationToken)
            .BindAsync(_ => CreateEntity(request, cancellationToken));
    }

    private async Task<Either<UserException, Unit>> CheckDuplicates(
        string clerkId,
        string username,
        CancellationToken cancellationToken)
    {
        var existingByClerk = await userRepository.GetByClerkId(clerkId, cancellationToken);
        return await existingByClerk.MatchAsync(
            u => new UserAlreadyExistsException(u.Id, clerkId),
            async () =>
            {
                var existingByUsername = await userRepository.GetByUsername(username, cancellationToken);
                return existingByUsername.Match<Either<UserException, Unit>>(
                    u => new UserAlreadyExistsException(u.Id, username),
                    () => Unit.Default);
            });
    }
    
    private async Task<Either<UserException, User>> CreateEntity(
        CreateUserCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var userId = UserId.New();
            
            var language = !string.IsNullOrEmpty(request.LanguageCode)
                ? LanguageCode.From(request.LanguageCode.Trim().ToLowerInvariant())
                : LanguageCode.English;
            
            var user = User.New(
                userId,
                request.ClerkId,
                UserRole.User,
                request.Username.Trim(),
                request.DisplayName?.Trim(),
                request.Email.Trim(),
                request.Bio,
                language,
                UserAttributes.Empty());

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