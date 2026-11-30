using Application.Common.Interfaces.Repositories.Users;
using Application.Users.Exceptions;
using Domain.Languages;
using Domain.Users;
using Domain.Users.Attributes;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Users.Commands;

public record UpdateUserCommand : IRequest<Either<UserException, User>>
{
    public required Guid UserId { get; init; }
    public required string Username { get; init; }
    public string? DisplayName { get; init; }
    public required string Email { get; init; }
    public string? Bio { get; init; }
    public string? LanguageCode { get; init; }
    public string? BirthDate { get; init; }
    public string? Website { get; init; }
    public string? Location { get; init; }
}

public class UpdateUserCommandHandler(IUserRepository userRepository)
    : IRequestHandler<UpdateUserCommand, Either<UserException, User>>
{
    public async Task<Either<UserException, User>> Handle(
        UpdateUserCommand request,
        CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);

        var existingUser = await userRepository.GetById(userId, cancellationToken);
        return await existingUser.MatchAsync(
            u => CheckDuplicates(u.Id, request.Username.Trim(), cancellationToken)
                .BindAsync(_ => UpdateEntity(u, request, cancellationToken)),
            () => new UserNotFoundException(userId));
    }

    private async Task<Either<UserException, Unit>> CheckDuplicates(
        UserId currentUserId,
        string username,
        CancellationToken cancellationToken)
    {
        var existingUser = await userRepository.GetByUsername(username, cancellationToken);
        return existingUser.Match<Either<UserException, Unit>>(
            u => u.Id == currentUserId ? Unit.Default : new UserAlreadyExistsException(u.Id, username),
            () => Unit.Default);
    }

    private async Task<Either<UserException, User>> UpdateEntity(
        User user,
        UpdateUserCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var languageCode = !string.IsNullOrWhiteSpace(request.LanguageCode)
                ? LanguageCode.From(request.LanguageCode)
                : null;

            var attributes = user.Attributes is not null
                ? UpdateExistingAttributes(user.Attributes, request)
                : UserAttributes.New(request.BirthDate, request.Website, request.Location);

            user.Update(
                request.Username.Trim(),
                request.DisplayName,
                request.Email.Trim(),
                request.Bio,
                languageCode,
                attributes);

            await userRepository.Update(user, cancellationToken);
            await userRepository.SaveChanges(cancellationToken);

            return user;
        }
        catch (Exception exception)
        {
            return new UserUnhandledException(user.Id, exception);
        }
    }

    private static UserAttributes UpdateExistingAttributes(UserAttributes attributes, UpdateUserCommand request)
    {
        attributes.Update(request.BirthDate, request.Website, request.Location);
        return attributes;
    }
}