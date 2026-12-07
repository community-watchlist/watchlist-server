using Application.Common.Exceptions;
using Application.Common.Interfaces.Integrations.Titles.Anime;
using Application.Common.Interfaces.Repositories.Episodes;
using Application.Common.Interfaces.Repositories.Titles;
using Application.Episodes.Dtos;
using Application.Episodes.Exceptions;
using Domain.Episodes;
using Domain.Titles;
using LanguageExt;
using MediatR;

namespace Application.Episodes.Commands;

public record GetEpisodeWithProviderCommand : IRequest<Either<EpisodeException, Episode>>
{
    public required Guid EpisodeId { get; init; }
    public required string TitleType { get; init; }
}

public class GetEpisodeWithProviderCommandHandler(
    IEpisodeRepository episodeRepository,
    ITitleRepository titleRepository,
    IAnimeProvider animeProvider)
    : IRequestHandler<GetEpisodeWithProviderCommand, Either<EpisodeException, Episode>>
{
    public async Task<Either<EpisodeException, Episode>> Handle(
        GetEpisodeWithProviderCommand request,
        CancellationToken cancellationToken)
    {
        var episodeId = new EpisodeId(request.EpisodeId);
        var episode = await episodeRepository.GetById(episodeId, cancellationToken);

        return await episode.MatchAsync(
            async e =>
            {
                var titleType = TitleType.From(request.TitleType);
                var title = await titleRepository.GetById(e.TitleId, titleType, cancellationToken);

                return await title.MatchAsync(async t =>
                    {
                        if (!e.IsStale)
                        {
                            return e;
                        }

                        var episodeMetadata = await FetchMetadata(e, cancellationToken);

                        return await episodeMetadata.MatchAsync(
                            em => UpdateEpisode(e, em, cancellationToken),
                            ex => ex);
                    },
                    () => new EpisodeTitleNotFoundException(e.Id, e.TitleId));

            },
            () => new EpisodeNotFoundException(episodeId));
    }

    private async Task<Either<EpisodeException, EpisodeMetadata>> FetchMetadata(
        Episode episode,
        CancellationToken cancellationToken)
    {
        var title = await titleRepository.GetById(episode.TitleId, null, cancellationToken);

        return await title.MatchAsync(
            async t =>
            {
                var episodeMetadata =
                    await GetEpisodeMetadata(t.Type, episode.ExternalId, episode.Provider, cancellationToken);

                return episodeMetadata.Match<Either<EpisodeException, EpisodeMetadata>>(
                    em => em,
                    e => new EpisodeCouldNotBeFetched(episode.Id, episode.ExternalId, episode.Provider));
            },
            () => new EpisodeTitleNotFoundException(episode.Id, episode.TitleId));
    }
    
    private async Task<Either<ProviderException, EpisodeMetadata>> GetEpisodeMetadata(
        TitleType titleType,
        string externalId,
        string provider,
        CancellationToken cancellationToken)
    {
        return titleType switch
        {
            var type when type.Equals(TitleType.Anime)
                => await animeProvider.GetEpisodeById(externalId, provider, cancellationToken),

            var type when type.Equals(TitleType.Series) 
                => throw new NotImplementedException(), // TODO: implement series provider
            
            _ => new ProviderUnhandledException(titleType.ToString())
        };
    }

    private async Task<Either<EpisodeException, Episode>> UpdateEpisode(
        Episode episode,
        EpisodeMetadata episodeMetadata,
        CancellationToken cancellationToken)
    {
        try
        {
            var parsedEpisode = EpisodeMetadata.ToDomainModel(episodeMetadata, episode.TitleId);
            
            episode.Update(
                parsedEpisode.Provider,
                parsedEpisode.ExternalId,
                parsedEpisode.OriginalTitle,
                parsedEpisode.Overview,
                parsedEpisode.Position,
                parsedEpisode.FetchedAt,
                parsedEpisode.Attributes);

            var updatedEpisode = await episodeRepository.Update(episode, cancellationToken);
            await episodeRepository.SaveChanges(cancellationToken);
            return updatedEpisode;
        }
        catch (Exception exception)
        {
            throw new EpisodeUnhandledException(episode.Id, exception);
        }
    }
}