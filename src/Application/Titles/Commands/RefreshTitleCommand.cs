using Application.Common.Interfaces.Integrations.Titles.Anime;
using Application.Common.Interfaces.Integrations.Titles.Movies;
using Application.Common.Interfaces.Repositories.Titles;
using Application.Titles.Dtos;
using Application.Titles.Exceptions;
using Domain.Titles;
using Domain.Titles.Attributes;
using LanguageExt;
using MediatR;

namespace Application.Titles.Commands;

public record RefreshTitleCommand : IRequest<Either<TitleException, Title>>
{
    public required Guid TitleId { get; init; }
}

public class RefreshTitleCommandHandler(
    ITitleRepository titleRepository,
    IMovieProvider movieProvider,
    IAnimeProvider animeProvider)
    : IRequestHandler<RefreshTitleCommand, Either<TitleException, Title>>
{
    public async Task<Either<TitleException, Title>> Handle(
        RefreshTitleCommand request,
        CancellationToken cancellationToken)
    {
        var titleId = new TitleId(request.TitleId);
        var title = titleRepository.GetById(titleId, null, cancellationToken);

        return await title.MatchAsync(
            async t =>
            {
                var titleMetadata = await GetTitleMetadata(t.Type, t.ExternalId, t.Provider, cancellationToken);

                return await titleMetadata.MatchAsync(
                    tm => UpdateEntity(t, tm, cancellationToken),
                    () => new TitleCouldNotBeFetched(t.Id, t.ExternalId, t.Provider));
            },
            () => new TitleNotFoundException(titleId));
    }

    private async Task<Option<TitleDetailsMetadata>> GetTitleMetadata(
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

            var type when type.Equals(TitleType.Movie) 
                => throw new NotImplementedException(), // TODO: implement series provider
            
            _ => null
        };
    }

    private async Task<Either<TitleException, Title>> UpdateEntity(
        Title title,
        TitleDetailsMetadata titleMetadata,
        CancellationToken cancellationToken)
    {
        try
        {
            var attributes = TitleAttributes.New(
                titleMetadata.Rating,
                titleMetadata.BackdropImageUrl,
                titleMetadata.OriginalLanguage,
                titleMetadata.ExternalScore,
                titleMetadata.ExternalScoreCount,
                titleMetadata.ReleaseDate,
                titleMetadata.ExternalPopularity,
                titleMetadata.Runtime,
                titleMetadata.Episodes,
                titleMetadata.MediaType,
                titleMetadata.AverageRuntime,
                titleMetadata.Aired,
                titleMetadata.Broadcast,
                titleMetadata.AlternativeLinks,
                titleMetadata.SocialLinks,
                titleMetadata.StreamingLinks,
                titleMetadata.Relations
            );

            title.Update(
                title.Type,
                titleMetadata.Provider,
                titleMetadata.ExternalId,
                titleMetadata.OriginalTitle,
                titleMetadata.Overview,
                titleMetadata.TitleReleaseStatus,
                titleMetadata.FetchedAt,
                attributes);

            var updatedTitle = await titleRepository.Update(title, cancellationToken);
            await titleRepository.SaveChanges(cancellationToken);
            return updatedTitle;
        }
        catch (Exception exception)
        {
            throw new TitleUnhadledException(title.Id, exception);
        }
    }
}