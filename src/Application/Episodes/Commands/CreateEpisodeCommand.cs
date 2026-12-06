using Application.Common.Helpers.Slugs;
using Application.Common.Interfaces.Repositories.Episodes;
using Application.Common.Interfaces.Repositories.Titles;
using Application.Episodes.Exceptions;
using Domain.Episodes;
using Domain.Episodes.Attributes;
using Domain.Episodes.Properties;
using Domain.Titles;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Episodes.Commands;

public record CreateEpisodeCommand : IRequest<Either<EpisodeException, Episode>>
{
    public required Guid TitleId { get; init; }
    public required string Provider { get; init; }
    public required string ExternalId { get; init; }
    public required string OriginalTitle { get; init; }
    public string? Overview { get; init; }
    public int Position { get; init; }
}

public class CreateEpisodeCommandHandler(
    ITitleRepository titleRepository,
    ITitlePropertiesRepository titlePropertiesRepository,
    IEpisodeRepository episodeRepository, 
    IEpisodePropertiesRepository episodePropertiesRepository)
    : IRequestHandler<CreateEpisodeCommand, Either<EpisodeException, Episode>>
{
    public async Task<Either<EpisodeException, Episode>> Handle(
        CreateEpisodeCommand request,
        CancellationToken cancellationToken)
    {
        var titleId = new TitleId(request.TitleId);
        var title = await titleRepository.GetById(titleId, null, cancellationToken);

        return await title.MatchAsync(
            t => CheckDuplicates(t.Id, request, cancellationToken)
                .BindAsync(
                    async _ =>
                    {
                        var titleProperties = await titlePropertiesRepository.GetByTitleId(t.Id, cancellationToken);

                        return await titleProperties.MatchAsync(
                            tp => CreateEntity(t.Id, tp.Slug, request, cancellationToken),
                            () => new EpisodeUnhandledException(EpisodeId.Empty()));
                    }),
            () => new EpisodeTitleNotFoundException(EpisodeId.Empty(), titleId));
    }

    private async Task<Either<EpisodeException, Unit>> CheckDuplicates(
        TitleId titleId,
        CreateEpisodeCommand request,
        CancellationToken cancellationToken)
    {
        var episodeByExternal = 
            await episodeRepository.GetByExternalId(request.ExternalId, request.Provider, cancellationToken);

        return await episodeByExternal.MatchAsync(
            ee => new EpisodeAlreadyExistsException(ee.Id),
            async () =>
            {
                var episodeWithPosition = 
                    await episodeRepository.GetByTitleIdAndPosition(titleId, request.Position, cancellationToken);

                return episodeWithPosition.Match<Either<EpisodeException, Unit>>(
                    ep => new EpisodeAlreadyExistsException(ep.Id),
                    () => Unit.Default);
            });
    }
    
    private async Task<string> CreateSlug(string title, int position, CancellationToken cancellationToken)
    {
        var titleWithPosition = $"{title}-{position}";
        var slug = SlugGenerator.Generate(titleWithPosition);
        var episodeSlugs = await episodePropertiesRepository.GetAllSlugs(slug, cancellationToken);
        return SlugGenerator.GenerateWithNumber(slug, episodeSlugs.ToHashSet());
    }
    
    private async Task<Either<EpisodeException, Episode>> CreateEntity(
        TitleId titleId,
        string titleSlug,
        CreateEpisodeCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var slug = await CreateSlug(titleSlug, request.Position, cancellationToken);

            var episode = Episode.New(
                id: EpisodeId.New(),
                titleId: titleId,
                provider: request.Provider,
                externalId: request.ExternalId,
                originalTitle: request.OriginalTitle,
                overview: request.Overview,
                position: request.Position,
                fetchedAt: null,
                attributes: EpisodeAttributes.Empty());

            var episodeProperties = EpisodeProperties.New(
                id: EpisodePropertiesId.New(),
                episodeId: episode.Id,
                slug: slug,
                scoreAverage: null,
                scoreCount: null,
                views: null);
            
            var addedEpisode = await episodeRepository.Add(episode, cancellationToken);
            await episodePropertiesRepository.Add(episodeProperties, cancellationToken);
            await episodeRepository.SaveChanges(cancellationToken);
            return addedEpisode;
        }
        catch (Exception exception)
        {
            throw new EpisodeUnhandledException(EpisodeId.Empty(), exception);
        }
    }
}