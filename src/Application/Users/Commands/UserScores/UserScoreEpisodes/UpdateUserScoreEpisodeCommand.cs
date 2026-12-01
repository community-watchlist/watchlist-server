using Application.Common.Interfaces.Repositories.Episodes;
using Application.Common.Interfaces.Repositories.Users;
using Application.Users.Exceptions;
using Domain.Episodes;
using Domain.Users;
using Domain.Users.UserScores;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Users.Commands.UserScores.UserScoreEpisodes;

public record UpdateUserScoreEpisodeCommand : IRequest<Either<UserScoreException, UserScoreEpisode>>
{
    public required Guid EpisodeId { get; init; }
    public required Guid UserId { get; init; }
    public required float Score { get; init; }
}

public class UpdateUserScoreEpisodeCommandHandler(
    IUserScoreEpisodeRepository userScoreEpisodeRepository,
    IUserRepository userRepository,
    IEpisodeRepository episodeRepository) 
    : IRequestHandler<UpdateUserScoreEpisodeCommand, Either<UserScoreException, UserScoreEpisode>>
{
    public async Task<Either<UserScoreException, UserScoreEpisode>> Handle(
        UpdateUserScoreEpisodeCommand request, 
        CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);
        var episodeId = new EpisodeId(request.EpisodeId);

       var existingUser = await userRepository.GetById(userId, cancellationToken);

        return await existingUser.MatchAsync(
            user => CheckEpisodeExists(user.Id, episodeId, cancellationToken)
                .BindAsync(_ => UpsertEntity(user.Id, episodeId, request.Score, cancellationToken)),
            () => new UserScoreUserNotFoundException(userId));
    }

    private async Task<Either<UserScoreException, Unit>> CheckEpisodeExists(
        UserId userId,
        EpisodeId episodeId,
        CancellationToken cancellationToken)
    {
        var episode = await episodeRepository.GetById(episodeId, cancellationToken);

        return episode.Match<Either<UserScoreException, Unit>>(
            _ => Unit.Default,
            () => new UserScoreEpisodeNotFoundException(userId, episodeId));
    }

    private async Task<Either<UserScoreException, UserScoreEpisode>> UpsertEntity(
        UserId userId,
        EpisodeId episodeId,
        float score,
        CancellationToken cancellationToken)
    {
        var existingScore = await userScoreEpisodeRepository.GetByUserAndEpisode(
            userId,
            episodeId,
            cancellationToken);

        return await existingScore.MatchAsync(
            userScoreEpisode => UpdateExisting(userScoreEpisode, score, cancellationToken),
            () => CreateNew(userId, episodeId, score, cancellationToken));
    }

    private async Task<Either<UserScoreException, UserScoreEpisode>> UpdateExisting(
        UserScoreEpisode userScoreEpisode,
        float score,
        CancellationToken cancellationToken)
    {
        try
        {
            userScoreEpisode.Update(score);

            await userScoreEpisodeRepository.Update(userScoreEpisode, cancellationToken);
            await userScoreEpisodeRepository.SaveChanges(cancellationToken);

            return userScoreEpisode;
        }
        catch (Exception exception)
        {
            return new UserScoreUnhandledException(userScoreEpisode.UserId, exception);
        }
    }

    private async Task<Either<UserScoreException, UserScoreEpisode>> CreateNew(
        UserId userId,
        EpisodeId episodeId,
        float score,
        CancellationToken cancellationToken)
    {
        try
        {
            var userScoreEpisode = UserScoreEpisode.New(userId, episodeId, score);

            await userScoreEpisodeRepository.Add(userScoreEpisode, cancellationToken);
            await userScoreEpisodeRepository.SaveChanges(cancellationToken);

            return userScoreEpisode;
        }
        catch (Exception exception)
        {
            return new UserScoreUnhandledException(userId, exception);
        }
    }
}