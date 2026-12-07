using Application.Common.Interfaces.Repositories.Episodes;
using Application.Episodes.Exceptions;
using Domain.Episodes;
using Domain.Episodes.Attributes;
using Domain.Titles;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Episodes.Commands;

public record UpdateEpisodeCommand : IRequest<Either<EpisodeException, Episode>>
{
    public required Guid EpisodeId { get; init; }
    public required string Provider { get; init; }
    public required string ExternalId { get; init; }
    public required string OriginalTitle { get; init; }
    public string? Overview { get; init; }
    public int Position { get; init; }
    public EpisodeAttributes? Attributes { get; init; }
}

public class UpdateEpisodeCommandHandler(IEpisodeRepository episodeRepository)
    : IRequestHandler<UpdateEpisodeCommand, Either<EpisodeException, Episode>>
{
    public async Task<Either<EpisodeException, Episode>> Handle(
        UpdateEpisodeCommand request,
        CancellationToken cancellationToken)
    {
        var episodeId = new EpisodeId(request.EpisodeId);
        var episode = await episodeRepository.GetById(episodeId, cancellationToken);

        return await episode.MatchAsync(
            e => CheckDuplicates(episodeId, e.TitleId, request, cancellationToken)
                .BindAsync(_ => UpdateEntity(e, request, cancellationToken)),
            () => new EpisodeNotFoundException(episodeId));
    }

    private async Task<Either<EpisodeException, Unit>> CheckDuplicates(
        EpisodeId episodeId,
        TitleId titleId,
        UpdateEpisodeCommand request,
        CancellationToken cancellationToken)
    {
        var episodeByExternal = 
            await episodeRepository.GetByExternalId(request.ExternalId, request.Provider, cancellationToken);

        var result = episodeByExternal.Match<Either<EpisodeException, Unit>>(
            ee => ee.Id == episodeId ? Unit.Default : new EpisodeAlreadyExistsException(ee.Id),
            () => Unit.Default);

        return await result.MatchAsync(
            async _ =>
            {
                var episodeWithPosition =
                    await episodeRepository.GetByTitleIdAndPosition(titleId, request.Position, cancellationToken);

                return episodeWithPosition.Match<Either<EpisodeException, Unit>>(
                    ep => ep.Id == episodeId ? Unit.Default : new EpisodeAlreadyExistsException(ep.Id),
                    () => Unit.Default);
            },
            e => e);
    }
    
    private async Task<Either<EpisodeException, Episode>> UpdateEntity(
        Episode episode,
        UpdateEpisodeCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var attributes = EpisodeAttributes.New(
                request.Attributes?.Runtime,
                request.Attributes?.PosterUrl,
                request.Attributes?.ReleaseDate,
                request.Attributes?.ExternalScore,
                request.Attributes?.ExternalScoreCount,
                request.Attributes?.AlternativeLinks,
                request.Attributes?.StreamingLinks);
            
            episode.Update(
                provider: request.Provider,
                externalId: request.ExternalId,
                originalTitle: request.OriginalTitle,
                overview: request.Overview,
                position: request.Position,
                fetchedAt: null,
                attributes: attributes);
            
            var updatedEntity = await episodeRepository.Update(episode, cancellationToken);
            await episodeRepository.SaveChanges(cancellationToken);
            return updatedEntity;
        }
        catch (Exception exception)
        {
            throw new EpisodeUnhandledException(EpisodeId.Empty(), exception);
        }
    }
}