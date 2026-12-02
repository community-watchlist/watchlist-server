using Application.Common.Interfaces.Repositories.Users;
using Application.Users.Exceptions;
using Domain.Titles;
using Domain.Users;
using Domain.Users.UserScores;
using LanguageExt;
using MediatR;

namespace Application.Users.Commands.UserScores.UserScoreTitles;

public record DeleteUserScoreTitleCommand
    : IRequest<Either<UserScoreException, UserScoreTitle>>
{
    public required Guid UserId { get; init; }
    public required Guid TitleId { get; init; }
}

public class DeleteUserScoreTitleCommandHandler(
    IUserScoreTitleRepository userScoreTitleRepository) 
    : IRequestHandler<DeleteUserScoreTitleCommand, 
        Either<UserScoreException, UserScoreTitle>>
{
    public async Task<Either<UserScoreException, UserScoreTitle>> Handle(
        DeleteUserScoreTitleCommand request,
        CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);
        var titleId = new TitleId(request.TitleId);

        var existingScore = await userScoreTitleRepository.GetByUserAndTitle(
            userId,
            titleId,
            cancellationToken);

        return await existingScore.MatchAsync(
            userScoreTitle => DeleteEntity(userScoreTitle, cancellationToken),
            () => new UserScoreTitleNotFoundException(userId, titleId));
    }
    
    private async Task<Either<UserScoreException, UserScoreTitle>> DeleteEntity(
        UserScoreTitle userScoreTitle,
        CancellationToken cancellationToken)
    {
        try
        {
            await userScoreTitleRepository.Delete(userScoreTitle, cancellationToken);
            await userScoreTitleRepository.SaveChanges(cancellationToken);
            
            return userScoreTitle;
        }
        catch (Exception exception)
        {
            return new UserScoreUnhandledException(userScoreTitle.UserId, exception);
        }
    }
}
