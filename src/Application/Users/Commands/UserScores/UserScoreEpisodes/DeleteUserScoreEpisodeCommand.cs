using Application.Common.Interfaces.Repositories.Users;
using Application.Users.Exceptions;
using Domain.Episodes;
using Domain.Users;
using Domain.Users.UserScores;
using LanguageExt;
using MediatR;

namespace Application.Users.Commands.UserScores.UserScoreEpisodes;

public record DeleteUserScoreEpisodeCommand : IRequest<Either<UserScoreException, UserScoreEpisode>>
{
    public required Guid UserId { get; init; }
    public required Guid EpisodeId { get; init; }
}

public class DeleteUserScoreEpisodeCommandHandler(
    IUserScoreEpisodeRepository userScoreEpisodeRepository)
    : IRequestHandler<DeleteUserScoreEpisodeCommand, Either<UserScoreException, UserScoreEpisode>>
{
    public async Task<Either<UserScoreException, UserScoreEpisode>> Handle(
        DeleteUserScoreEpisodeCommand request,
        CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);
        var episodeId = new EpisodeId(request.EpisodeId);

        var existingScore = await userScoreEpisodeRepository.GetByUserAndEpisode(
            userId, 
            episodeId,
            cancellationToken);
        return await existingScore.MatchAsync(
            userScoreEpisode => DeleteEntity(userScoreEpisode, cancellationToken),
            () => new UserScoreEpisodeNotFoundException(userId, episodeId));
    }
    
    private async Task<Either<UserScoreException, UserScoreEpisode>> DeleteEntity(
        UserScoreEpisode userScoreEpisode,
        CancellationToken cancellationToken)
    {
        try
        {
            await userScoreEpisodeRepository.Delete(userScoreEpisode, cancellationToken);
            await userScoreEpisodeRepository.SaveChanges(cancellationToken);

            return userScoreEpisode;
        }
        catch (Exception exception)
        {
            return new UserScoreUnhandledException(userScoreEpisode.UserId, exception);
        }
    }
}