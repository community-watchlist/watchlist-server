using Application.Common.Interfaces.Repositories.Titles;
using Application.Common.Interfaces.Repositories.Users;
using Application.Users.Exceptions;
using Domain.Titles;
using Domain.Users;
using Domain.Users.UserScores;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Users.Commands.UserScores.UserScoreTitles;

public record UpdateUserScoreTitleCommand : IRequest<Either<UserScoreException, UserScoreTitle>>
{
    public required Guid UserId { get; init; }
    public required Guid TitleId { get; init; }
    public required float Score { get; init; }
}

public class UpdateUserScoreTitleCommandHandler(
    IUserScoreTitleRepository userScoreTitleRepository,
    IUserRepository userRepository,
    ITitleRepository titleRepository)
    : IRequestHandler<UpdateUserScoreTitleCommand, Either<UserScoreException, UserScoreTitle>>
{
    public async Task<Either<UserScoreException, UserScoreTitle>> Handle(
        UpdateUserScoreTitleCommand request,
        CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);
        var titleId = new TitleId(request.TitleId);

        var existingUser = await userRepository.GetById(userId, cancellationToken);

        return await existingUser.MatchAsync(
            user => CheckTitleExists(user.Id, titleId, cancellationToken)
                .BindAsync(_ => UpsertEntity(user.Id, titleId, request.Score, cancellationToken)),
            () => new UserScoreUserNotFoundException(userId));
    }

    private async Task<Either<UserScoreException, Unit>> CheckTitleExists(
        UserId userId,
        TitleId titleId,
        CancellationToken cancellationToken)
    {
        var title = await titleRepository.GetById(titleId, null, cancellationToken);

        return title.Match<Either<UserScoreException, Unit>>(
            _ => Unit.Default,
            () => new UserScoreTitleNotFoundException(userId, titleId));
    }

    private async Task<Either<UserScoreException, UserScoreTitle>> UpsertEntity(
        UserId userId,
        TitleId titleId,
        float score,
        CancellationToken cancellationToken)
    {
        var existingScore = await userScoreTitleRepository.GetByUserAndTitle(
            userId,
            titleId,
            cancellationToken);

        return await existingScore.MatchAsync(
            userScore => UpdateExisting(userScore, score, cancellationToken),
            () => CreateNew(userId, titleId, score, cancellationToken));
    }

    private async Task<Either<UserScoreException, UserScoreTitle>> UpdateExisting(
        UserScoreTitle userScore,
        float score,
        CancellationToken cancellationToken)
    {
        try
        {
            userScore.Update(score);

            await userScoreTitleRepository.Update(userScore, cancellationToken);
            await userScoreTitleRepository.SaveChanges(cancellationToken);

            return userScore;
        }
        catch (Exception exception)
        {
            return new UserScoreUnhandledException(userScore.UserId, exception);
        }
    }

    private async Task<Either<UserScoreException, UserScoreTitle>> CreateNew(
        UserId userId,
        TitleId titleId,
        float score,
        CancellationToken cancellationToken)
    {
        try
        {
            var userScore = UserScoreTitle.New(userId, titleId, score);

            await userScoreTitleRepository.Add(userScore, cancellationToken);
            await userScoreTitleRepository.SaveChanges(cancellationToken);

            return userScore;
        }
        catch (Exception exception)
        {
            return new UserScoreUnhandledException(userId, exception);
        }
    }
}