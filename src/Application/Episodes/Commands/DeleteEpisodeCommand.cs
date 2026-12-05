using Application.Common.Interfaces.Repositories.Episodes;
using Application.Episodes.Exceptions;
using Domain.Episodes;
using LanguageExt;
using MediatR;

namespace Application.Episodes.Commands;

public record DeleteEpisodeCommand : IRequest<Either<EpisodeException, Episode>>
{
    public required Guid EpisodeId { get; init; }
}

public class DeleteEpisodeCommandHandler(IEpisodeRepository episodeRepository)
    : IRequestHandler<DeleteEpisodeCommand, Either<EpisodeException, Episode>>
{
    public async Task<Either<EpisodeException, Episode>> Handle(
        DeleteEpisodeCommand request,
        CancellationToken cancellationToken)
    {
        var episodeId = new EpisodeId(request.EpisodeId);
        var episode = await episodeRepository.GetById(episodeId, cancellationToken);

        return await episode.MatchAsync(
            e => DeleteEntity(e, cancellationToken),
            () => new EpisodeNotFoundException(episodeId));
    }
    
    private async Task<Either<EpisodeException, Episode>> DeleteEntity(
        Episode episode,
        CancellationToken cancellationToken)
    {
        try
        {
            await episodeRepository.Delete(episode, cancellationToken);
            await episodeRepository.SaveChanges(cancellationToken);
            return episode;
        }
        catch (Exception exception)
        {
            throw new EpisodeUnhandledException(EpisodeId.Empty(), exception);
        }
    }
}