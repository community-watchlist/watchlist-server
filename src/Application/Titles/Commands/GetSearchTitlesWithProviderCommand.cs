using Application.Common.Exceptions;
using Application.Common.Helpers.Slugs;
using Application.Common.Interfaces.Integrations.Titles.Anime;
using Application.Common.Interfaces.Integrations.Titles.Movies;
using Application.Common.Interfaces.Repositories.Titles;
using Application.Titles.Dtos;
using Application.Titles.Exceptions;
using Collections = System.Collections.Generic;
using Domain.Titles;
using Domain.Titles.Poster;
using Domain.Titles.Properties;
using LanguageExt;
using LanguageExt.UnsafeValueAccess;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Titles.Commands;

public record GetSearchTitlesWithProviderCommand : IRequest<Either<TitleException, IReadOnlyList<Title>>>
{
    public required string Query { get; init; }
    public required string TitleType { get; init; }
}

public class SearchTitleWithProviderCommandHandler(
    ITitleRepository titleRepository,
    ITitlePosterRepository titlePosterRepository,
    ITitlePropertiesRepository titlePropertiesRepository,
    IMovieProvider movieProvider,
    IAnimeProvider animeProvider)
    : IRequestHandler<GetSearchTitlesWithProviderCommand, Either<TitleException, IReadOnlyList<Title>>>
{
    public async Task<Either<TitleException, IReadOnlyList<Title>>> Handle(
        GetSearchTitlesWithProviderCommand request,
        CancellationToken cancellationToken)
    {
        var titleType = TitleType.From(request.TitleType);
        var titleMetadata = await GetSearchTitleMetadata(titleType, request.Query, cancellationToken);

        return await titleMetadata.MatchAsync(
            tm => UpsertTitles(tm, cancellationToken),
            e => new TitlesCouldNotBeFetched(TitleId.Empty(), e));
    }
    
    private async Task<Either<ProviderException, IReadOnlyList<TitleMetadata>>> GetSearchTitleMetadata(
        TitleType titleType,
        string query,
        CancellationToken cancellationToken)
    {
        return titleType switch
        {
            var type when type.Equals(TitleType.Movie)
                => await movieProvider.GetBySearch(query, cancellationToken),

            var type when type.Equals(TitleType.Anime)
                => await animeProvider.GetBySearch(query, cancellationToken),

            var type when type.Equals(TitleType.Series) 
                => throw new NotImplementedException(), // TODO: implement series provider
            
            _ => new ProviderUnhandledException(titleType.ToString())
        };
    }
    
    private async Task<string> CreateSlug(string title, Collections.HashSet<string> occupied, CancellationToken cancellationToken)
    {
        var slug = SlugGenerator.Generate(title);
        var titleSlugs = await titlePropertiesRepository.GetAllSlugs(slug, cancellationToken);
        Collections.HashSet<string> totalOccupied = titleSlugs.ToHashSet();
        totalOccupied.UnionWith(occupied);
        
        return SlugGenerator.GenerateWithNumber(title, totalOccupied);
    }

    private async Task<Either<TitleException, IReadOnlyList<Title>>> UpsertTitles(
        IReadOnlyList<TitleMetadata> titleMetadata,
        CancellationToken cancellationToken)
    {
        List<Either<TitleException, Title>> resultTitles = []; 
        Collections.HashSet<string> occupiedSlugs = [];
        
        foreach (var title in titleMetadata)
        {
            var existingTitle = 
                await titleRepository.GetByExternalId(title.ExternalId, title.Provider, cancellationToken);

            if (existingTitle.IsSome && !existingTitle.ValueUnsafe().IsStale)
            {
                resultTitles.Add(existingTitle.ValueUnsafe());
                continue;
            }
            
            var changedTitle = await existingTitle.MatchAsync(
                et => UpdateTitle(et, title, cancellationToken),
                () => CreateTitle(title, occupiedSlugs, cancellationToken));

            await changedTitle.MatchAsync(
                t => UpsertTitlePoster(t.Id, title.Poster, cancellationToken),
                e => e);
            
            resultTitles.Add(changedTitle);
        }
        await titleRepository.SaveChanges(cancellationToken);
        
        return resultTitles.Sequence().Map(x => (IReadOnlyList<Title>)x.ToList());
    }

    private async Task<Either<TitleException, Title>> CreateTitle(
        TitleMetadata titleMetadata,
        Collections.HashSet<string> occupiedSlugs,
        CancellationToken cancellationToken)
    {
        try
        {
            var title = TitleMetadata.ToDomainModel(titleMetadata);
            var slug = await CreateSlug(title.OriginalTitle, occupiedSlugs, cancellationToken);
            occupiedSlugs.Add(slug);
            
            var newTitle = Title.New(
                id: TitleId.New(),
                type: title.Type,
                provider: title.Provider,
                externalId: title.ExternalId,
                originalTitle: title.OriginalTitle,
                overview: title.Overview,
                titleReleaseStatus: title.TitleReleaseStatus,
                fetchedAt: title.FetchedAt,
                attributes: title.Attributes);
            
            var titleProperties = TitleProperties.New(
                id: TitlePropertiesId.New(),
                titleId: newTitle.Id,
                slug: slug,
                scoreAverage: null,
                scoreCount: null,
                views: null);
            
            await titlePropertiesRepository.Add(titleProperties, cancellationToken);
            return await titleRepository.Add(newTitle, cancellationToken);
        }
        catch (Exception exception)
        {
            throw new TitleUnhandledException(TitleId.Empty(), exception);
        }
    } 
    
    private async Task<Either<TitleException, Title>> UpdateTitle(
        Title existingTitle,
        TitleMetadata titleMetadata,
        CancellationToken cancellationToken)
    {
        try
        {
            var title = TitleMetadata.ToDomainModel(titleMetadata);
            
            existingTitle.Update(
                title.Type,
                title.Provider,
                title.ExternalId,
                title.OriginalTitle,
                title.Overview,
                title.TitleReleaseStatus,
                title.FetchedAt,
                title.Attributes);
            
            return await titleRepository.Update(existingTitle, cancellationToken);
        }
        catch (Exception exception)
        {
            throw new TitleUnhandledException(TitleId.Empty(), exception);
        }
    } 
    
    private async Task<Either<TitleException, Unit>> UpsertTitlePoster(
        TitleId titleId,
        TitlePosterMetadata? titlePosterMetadata,
        CancellationToken cancellationToken)
    {
        if (titlePosterMetadata == null)
        {
            return Unit.Default;
        }
        var poster = await titlePosterRepository.GetByTitleId(titleId, cancellationToken);

        return await poster.MatchAsync(
            p => UpdateTitlePoster(p, titlePosterMetadata, cancellationToken),
            () => CreateTitlePoster(titleId, titlePosterMetadata, cancellationToken));
    }
    
    private async Task<Either<TitleException, Unit>> CreateTitlePoster(
        TitleId titleId,
        TitlePosterMetadata titlePosterMetadata,
        CancellationToken cancellationToken)
    {
        try
        {
            var titlePoster = TitlePoster.New(
                TitlePosterId.New(),
                titleId,
                titlePosterMetadata.OriginalFilename,
                titlePosterMetadata.Url);
            
            await titlePosterRepository.Add(titlePoster, cancellationToken);
            return Unit.Default;
        }
        catch (Exception exception)
        {
            throw new TitleUnhandledException(titleId, exception);
        }
    }
    
    private async Task<Either<TitleException, Unit>> UpdateTitlePoster(
        TitlePoster titlePoster,
        TitlePosterMetadata titlePosterMetadata,
        CancellationToken cancellationToken)
    {
        try
        {
            // Remove old image from the filesystem if present
            if (File.Exists(titlePoster.FileUrl))
            {
                File.Delete(titlePoster.FileUrl);
            }
            
            titlePoster.Update(
                titlePosterMetadata.OriginalFilename,
                titlePosterMetadata.Url);
            
            await titlePosterRepository.Update(titlePoster, cancellationToken);
            return Unit.Default;
        }
        catch (Exception exception)
        {
            throw new TitleUnhandledException(titlePoster.TitleId, exception);
        }
    }
}