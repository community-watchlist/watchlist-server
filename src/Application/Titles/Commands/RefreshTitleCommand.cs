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

            var type when type.Equals(TitleType.Series) 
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