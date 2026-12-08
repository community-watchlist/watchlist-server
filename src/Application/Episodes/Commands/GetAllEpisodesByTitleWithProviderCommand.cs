using Application.Common.Exceptions;
using Application.Common.Helpers.Slugs;
using Application.Common.Interfaces.Integrations.Titles.Anime;
using Application.Common.Interfaces.Repositories.Episodes;
using Application.Common.Interfaces.Repositories.Titles;
using Application.Episodes.Dtos;
using Application.Episodes.Exceptions;
using Collections = System.Collections.Generic;
using Domain.Episodes;
using Domain.Episodes.Properties;
using Domain.Titles;
using LanguageExt;
using LanguageExt.UnsafeValueAccess;
using MediatR;

namespace Application.Episodes.Commands;

public record GetAllEpisodesByTitleWithProviderCommand : IRequest<Either<EpisodeException, IReadOnlyList<Episode>>>
{
    public required Guid TitleId { get; init; }
    public required string TitleType { get; init; }
}

public class GetAllEpisodesByTitleWithProviderCommandHandler(
    ITitleRepository titleRepository,
    IEpisodeRepository episodeRepository,
    IEpisodePropertiesRepository episodePropertiesRepository,
    IAnimeProvider animeProvider)
    : IRequestHandler<GetAllEpisodesByTitleWithProviderCommand, Either<EpisodeException, IReadOnlyList<Episode>>>
{
    public async Task<Either<EpisodeException, IReadOnlyList<Episode>>> Handle(
        GetAllEpisodesByTitleWithProviderCommand request,
        CancellationToken cancellationToken)
    {
        var titleId = new TitleId(request.TitleId);
        var titleType = TitleType.From(request.TitleType);
        var title = await titleRepository.GetById(titleId, titleType, cancellationToken);

        return await title.MatchAsync(
            async t =>
            {
                var episodeMetadata = 
                    await GetEpisodeMetadata(titleType, t.ExternalId, t.Provider, cancellationToken);

                return await episodeMetadata.MatchAsync(
                    em => UpsertEpisodes(t, em, cancellationToken),
                    ex => new EpisodesCouldNotBeFetched(EpisodeId.Empty(), ex));
            }, 
            () => new EpisodeTitleNotFoundException(EpisodeId.Empty(), titleId));
    }
    
    private async Task<Either<ProviderException, IReadOnlyList<EpisodeMetadata>>> GetEpisodeMetadata(
        TitleType titleType,
        string externalId,
        string provider,
        CancellationToken cancellationToken)
    {
        return titleType switch
        {
            var type when type.Equals(TitleType.Anime)
                => await animeProvider.GetEpisodesByAnimeId(externalId, provider, cancellationToken),

            var type when type.Equals(TitleType.Series) 
                => throw new NotImplementedException(), // TODO: implement series provider
            
            _ => new ProviderUnhandledException(titleType.ToString())
        };
    }
    
    private async Task<string> CreateSlug(
        string title,
        int position,
        Collections.HashSet<string> occupied,
        CancellationToken cancellationToken)
    {
        var titleWithPosition = $"{title}-{position}";
        var slug = SlugGenerator.Generate(titleWithPosition);
        var episodeSlugs = await episodePropertiesRepository.GetAllSlugs(slug, cancellationToken);
        Collections.HashSet<string> totalOccupied = episodeSlugs.ToHashSet();
        totalOccupied.UnionWith(occupied);
        
        return SlugGenerator.GenerateWithNumber(slug, totalOccupied);
    }
    
    private async Task<Either<EpisodeException, IReadOnlyList<Episode>>> UpsertEpisodes(
        Title title,
        IReadOnlyList<EpisodeMetadata> episodeMetadata,
        CancellationToken cancellationToken)
    {
        List<Either<EpisodeException, Episode>> resultEpisodes = []; 
        Collections.HashSet<string> occupiedSlugs = [];

        foreach (var episode in episodeMetadata)
        {
            var existingEpisode = 
                await episodeRepository.GetByExternalIdWithTracking(episode.ExternalId, episode.Provider, cancellationToken);

            if (existingEpisode.IsSome && !existingEpisode.ValueUnsafe().IsStale)
            {
                resultEpisodes.Add(existingEpisode.ValueUnsafe());
                continue;
            }
            
            var changedEpisode = await existingEpisode.MatchAsync(
                em => UpdateEpisode(em, episode, cancellationToken),
                () => CreateEpisode(title, episode, occupiedSlugs, cancellationToken));
            
            resultEpisodes.Add(changedEpisode);
        }
        await episodeRepository.SaveChanges(cancellationToken);
        
        return resultEpisodes.Sequence().Map(x => (IReadOnlyList<Episode>)x.ToList());
    }

    private async Task<Either<EpisodeException, Episode>> CreateEpisode(
        Title title,
        EpisodeMetadata episodeMetadata,
        Collections.HashSet<string> occupiedSlugs,
        CancellationToken cancellationToken)
    {
        try
        {
            var episode = EpisodeMetadata.ToDomainModel(episodeMetadata, title.Id);
            var slug = await CreateSlug(title.OriginalTitle, episode.Position, occupiedSlugs, cancellationToken);
            occupiedSlugs.Add(slug);
            
            var newEpisode = Episode.New(
                id: EpisodeId.New(),
                titleId: title.Id,
                provider: episode.Provider,
                externalId: episode.ExternalId,
                originalTitle: episode.OriginalTitle,
                overview: episode.Overview,
                position: episode.Position,
                fetchedAt: episode.FetchedAt,
                attributes: episode.Attributes);
            
            var episodesProperties = EpisodeProperties.New(
                id: EpisodePropertiesId.New(),
                episodeId: newEpisode.Id,
                slug: slug,
                scoreAverage: null,
                scoreCount: null,
                views: null);
            
            await episodePropertiesRepository.Add(episodesProperties, cancellationToken);
            return await episodeRepository.Add(newEpisode, cancellationToken);
        }
        catch (Exception exception)
        {
            throw new EpisodeUnhandledException(EpisodeId.Empty(), exception);
        }
    } 
    
    private async Task<Either<EpisodeException, Episode>> UpdateEpisode(
        Episode existingEpisode,
        EpisodeMetadata episodeMetadata,
        CancellationToken cancellationToken)
    {
        try
        {
            var episode = EpisodeMetadata.ToDomainModel(episodeMetadata, existingEpisode.TitleId);
            
            existingEpisode.Update(
                episode.Provider,
                episode.ExternalId,
                episode.OriginalTitle,
                episode.Overview,
                episode.Position,
                episode.FetchedAt,
                episode.Attributes);
            
            return await episodeRepository.Update(existingEpisode, cancellationToken);
        }
        catch (Exception exception)
        {
            throw new EpisodeUnhandledException(EpisodeId.Empty(), exception);
        }
    } 
}