using Application.Common.Exceptions;
using Application.Common.Helpers.Slugs;
using Application.Common.Interfaces.Integrations.Titles.Anime;
using Application.Common.Interfaces.Repositories.Episodes;
using Application.Common.Interfaces.Repositories.Titles;
using Application.Episodes.Dtos;
using Application.Episodes.Exceptions;
using Domain.Episodes;
using Domain.Episodes.Properties;
using Domain.Titles;
using LanguageExt;
using LanguageExt.UnsafeValueAccess;
using MediatR;

namespace Application.Episodes.Commands;

public record GetAllEpisodesByTitleAndPositionWithProviderCommand : IRequest<Either<EpisodeException, Episode>>
{
    public required Guid TitleId { get; init; }
    public required int Position { get; init; }
    public required string TitleType { get; init; }
}

public class GetAllEpisodesByTitleAndPositionWithProviderCommandHandler(
    ITitleRepository titleRepository,
    IEpisodeRepository episodeRepository,
    IEpisodePropertiesRepository episodePropertiesRepository,
    IAnimeProvider animeProvider)
    : IRequestHandler<GetAllEpisodesByTitleAndPositionWithProviderCommand, Either<EpisodeException, Episode>>
{
    public async Task<Either<EpisodeException, Episode>> Handle(
        GetAllEpisodesByTitleAndPositionWithProviderCommand request,
        CancellationToken cancellationToken)
    {
        var titleId = new TitleId(request.TitleId);
        var titleType = TitleType.From(request.TitleType);
        var title = titleRepository.GetById(titleId, titleType, cancellationToken);
        
        return await title.MatchAsync(
            async t =>
            {
                var episode = 
                    await episodeRepository.GetByTitleIdAndPosition(titleId, request.Position, cancellationToken);

                if (episode.IsSome && !episode.ValueUnsafe().IsStale)
                {
                    return episode.ValueUnsafe();
                }
                    
                var episodeMetadata = 
                    await GetEpisodeMetadata(titleType, t.ExternalId, t.Provider, request.Position, cancellationToken);

                return await episodeMetadata.MatchAsync<Either<EpisodeException, Episode>>(
                    em => episode.MatchAsync(
                        ep => UpdateEpisode(ep, em, cancellationToken),
                        () => CreateEpisode(t, em, cancellationToken)),
                    ex => new EpisodesCouldNotBeFetched(EpisodeId.Empty(), ex));
            }, 
            () => new EpisodeTitleNotFoundException(EpisodeId.Empty(), titleId));
    }
    
    private async Task<Either<ProviderException, EpisodeMetadata>> GetEpisodeMetadata(
        TitleType titleType,
        string externalId,
        string provider,
        int position,
        CancellationToken cancellationToken)
    {
        return titleType switch
        {
            var type when type.Equals(TitleType.Anime)
                => await animeProvider.GetEpisodeByPosition(externalId, position.ToString(), provider, cancellationToken),

            var type when type.Equals(TitleType.Series) 
                => throw new NotImplementedException(), // TODO: implement series provider
            
            _ => new ProviderUnhandledException(titleType.ToString())
        };
    }
    
    private async Task<string> CreateSlug(string title, int position, CancellationToken cancellationToken)
    {
        var titleWithPosition = $"{title}-{position}";
        var slug = SlugGenerator.Generate(titleWithPosition);
        var episodeSlugs = await episodePropertiesRepository.GetAllSlugs(slug, cancellationToken);
        return SlugGenerator.GenerateWithNumber(slug, episodeSlugs.ToHashSet());
    }

    private async Task<Either<EpisodeException, Episode>> CreateEpisode(
        Title title,
        EpisodeMetadata episodeMetadata,
        CancellationToken cancellationToken)
    {
        try
        {
            var episode = EpisodeMetadata.ToDomainModel(episodeMetadata, title.Id);
            var slug = await CreateSlug(title.OriginalTitle, episode.Position, cancellationToken);
            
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