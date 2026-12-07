using Application.Common.Exceptions;
using Application.Common.Interfaces.Integrations.Titles.Anime;
using Application.Common.Interfaces.Integrations.Titles.Movies;
using Application.Common.Interfaces.Repositories.Genres;
using Application.Common.Interfaces.Repositories.Titles;
using Application.Common.Interfaces.Repositories.Users;
using Application.Genres.Dtos;
using Application.Titles.Dtos;
using Application.Titles.Exceptions;
using Domain.Genres;
using Domain.Titles;
using Domain.Titles.Poster;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Titles.Commands;

public record GetTitleWithProviderCommand : IRequest<Either<TitleException, Title>>
{
    public required Guid TitleId { get; init; }
    public required string TitleType { get; init; }
}

public class GetTitleWithProviderCommandHandler(
    ITitleRepository titleRepository,
    ITitlePosterRepository titlePosterRepository,
    IGenreRepository genreRepository,
    ITitleGenreRepository titleGenreRepository,
    ITitlePropertiesRepository titlePropertiesRepository,
    IUserScoreTitleRepository userScoreTitleRepository,
    IMovieProvider movieProvider,
    IAnimeProvider animeProvider)
    : IRequestHandler<GetTitleWithProviderCommand, Either<TitleException, Title>>
{
    public async Task<Either<TitleException, Title>> Handle(
        GetTitleWithProviderCommand request,
        CancellationToken cancellationToken)
    {
        var titleId = new TitleId(request.TitleId);
        var titleType = TitleType.From(request.TitleType);
        var title = await titleRepository.GetById(titleId, titleType, cancellationToken);

        return await title.MatchAsync(
            async t =>
            {
                if (!t.IsStale && t.IsDetailed)
                {
                    return t;
                }
                var titleMetadata = await GetTitleMetadata(t.Type, t.ExternalId, t.Provider, cancellationToken);

                return await titleMetadata.MatchAsync(
                    tm =>
                        UpsertTitlePoster(t.Id, tm.Poster, cancellationToken)
                            .BindAsync(_ => UpdateTitleGenres(t.Id, tm.Genres, cancellationToken))
                            .BindAsync(_ => UpdateTitle(t, tm, cancellationToken)),
                    e => new TitleCouldNotBeFetched(t.Id, t.ExternalId, t.Provider, e));
            },
            () => new TitleNotFoundException(titleId));
    }

    private async Task<Either<ProviderException, TitleDetailsMetadata>> GetTitleMetadata(
        TitleType titleType,
        string externalId,
        string provider,
        CancellationToken cancellationToken)
    {
        return titleType switch
        {
            var type when type.Equals(TitleType.Movie)
                => await movieProvider.GetMovieById(externalId, provider, cancellationToken),

            var type when type.Equals(TitleType.Anime)
                => await animeProvider.GetAnimeById(externalId, provider, cancellationToken),

            var type when type.Equals(TitleType.Series) 
                => throw new NotImplementedException(), // TODO: implement series provider
            
            _ => new ProviderUnhandledException(titleType.ToString())
        };
    }

    private async Task<Either<TitleException, Title>> UpdateTitle(
        Title title,
        TitleDetailsMetadata titleMetadata,
        CancellationToken cancellationToken)
    {
        try
        {
            var parsedTitle = TitleDetailsMetadata.ToDomainModel(titleMetadata);
            
            title.Update(
                title.Type,
                parsedTitle.Provider,
                parsedTitle.ExternalId,
                parsedTitle.OriginalTitle,
                parsedTitle.Overview,
                parsedTitle.TitleReleaseStatus,
                parsedTitle.FetchedAt,
                parsedTitle.Attributes);

            await UpdateTitleProperties(title.Id, cancellationToken);

            var updatedTitle = await titleRepository.Update(title, cancellationToken);
            await titleRepository.SaveChanges(cancellationToken);
            return updatedTitle;
        }
        catch (Exception exception)
        {
            throw new TitleUnhandledException(title.Id, exception);
        }
    }

    private async Task<Either<TitleException, Unit>> UpdateTitleProperties(
        TitleId titleId,
        CancellationToken cancellationToken)
    {
        var titleProperties = await titlePropertiesRepository.GetByTitleId(titleId, cancellationToken);
        var userScores = await userScoreTitleRepository.GetByTitleId(titleId, cancellationToken);
        return await titleProperties.MatchAsync(async tp =>
            {
                try
                {
                    float? averageScore = userScores.Count != 0
                        ? userScores.Average(score => score.Score)
                        : null;
                    
                    tp.Update(
                        slug: tp.Slug,
                        scoreAverage: averageScore,
                        userScores.Count,
                        tp.Views
                        );

                    await titlePropertiesRepository.Update(tp, cancellationToken);
                    return Unit.Default;
                }
                catch (Exception exception)
                {
                    throw new TitleUnhandledException(titleId, exception);
                }
            },
            () => Unit.Default);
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
            await titlePosterRepository.SaveChanges(cancellationToken);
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
            await titlePosterRepository.SaveChanges(cancellationToken);
            return Unit.Default;
        }
        catch (Exception exception)
        {
            throw new TitleUnhandledException(titlePoster.TitleId, exception);
        }
    }
    
    private async Task<Either<TitleException, Unit>> UpdateTitleGenres(
        TitleId titleId,
        IReadOnlyList<GenreMetadata> genres,
        CancellationToken cancellationToken)
    {
        var syncGenresResult = await SyncGenres(genres, cancellationToken);

        return await syncGenresResult.MatchAsync(
            _ => SyncTitleGenres(titleId, genres, cancellationToken),
            exception => exception);
    }

    private async Task<Either<TitleException, Unit>> SyncGenres(
        IReadOnlyList<GenreMetadata> titleGenres,
        CancellationToken cancellationToken)
    {
        var genres = await genreRepository.GetAll(cancellationToken);
        
        try
        {
            // add missing genres
            var absentGenres = titleGenres.ExceptBy(
                genres.Select(x => x.OriginalName), 
                x => x.Name, 
                StringComparer.OrdinalIgnoreCase);
            
            foreach (var genre in absentGenres)
            {
                var newGenre = Genre.New(
                    GenreId.New(),
                    genre.Name);

                await genreRepository.Add(newGenre, cancellationToken);
            }
            
            await genreRepository.SaveChanges(cancellationToken);
            return Unit.Default;
        }
        catch (Exception exception)
        {
            throw new TitleUnhandledException(TitleId.Empty(), exception);
        }
    }

    private async Task<Either<TitleException, Unit>> SyncTitleGenres(
        TitleId titleId,
        IReadOnlyList<GenreMetadata> tilteGenresMetadata,
        CancellationToken cancellationToken)
    {
        var titleGenres = 
            await titleGenreRepository.GetAllByTitleIdWithGenres(titleId, cancellationToken);
        var genres = await genreRepository.GetAll(cancellationToken);
        
        try
        {
            // remove genres that are not present in the title from title
            var redundantGenres = titleGenres.ExceptBy(
                tilteGenresMetadata.Select(x => x.Name),
                x => x.Genre!.OriginalName,
                StringComparer.OrdinalIgnoreCase);
            
            foreach (var titleGenre in redundantGenres)
            {
                await titleGenreRepository.Delete(titleGenre, cancellationToken);
            }

            // add genres that were not present in the title to title
            var absentGenres = tilteGenresMetadata.ExceptBy(
                titleGenres.Select(x => x.Genre!.OriginalName),
                x => x.Name,
                StringComparer.OrdinalIgnoreCase)
                .Select(x => genres.First(g 
                    => g.OriginalName.Equals(x.Name, StringComparison.OrdinalIgnoreCase)));

            foreach (var titleGenre in absentGenres)
            {
                var newTitleGenre = TitleGenre.New(titleId, titleGenre.Id);
                
                await titleGenreRepository.Add(newTitleGenre, cancellationToken);
            }
            
            await titleGenreRepository.SaveChanges(cancellationToken);
            return Unit.Default;
        }
        catch (Exception exception)
        {
            throw new TitleUnhandledException(titleId, exception);
        }
    }
}