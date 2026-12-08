using Application.Common.Interfaces.Repositories.Titles;
using Application.Titles.Exceptions;
using Domain.Titles;
using Domain.Titles.Attributes;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Titles.Commands;

public record UpdateTitleCommand : IRequest<Either<TitleException, Title>>
{
    public required Guid TitleId { get; init; }
    public required string TitleType { get; init; }
    public required string Provider { get; init; }
    public required string ExternalId { get; init; }
    public required string OriginalTitle { get; init; }
    public string? Overview { get; init; }
    public required string TitleReleaseStatus { get; init; }    
    public TitleAttributes? Attributes { get; init; }
}

public class UpdateTitleCommandHandler(ITitleRepository titleRepository)
    : IRequestHandler<UpdateTitleCommand, Either<TitleException, Title>>
{
    public async Task<Either<TitleException, Title>> Handle(
        UpdateTitleCommand request,
        CancellationToken cancellationToken)
    {
        var titleId = new TitleId(request.TitleId);
        var title = await titleRepository.GetById(titleId, null, cancellationToken);

        return await title.MatchAsync(
            t => CheckDuplicates(t.Id, request.ExternalId, request.Provider, cancellationToken)
                .BindAsync(_ => UpdateEntity(t,  request, cancellationToken)),
            () => new TitleNotFoundException(titleId));
    }

    private async Task<Either<TitleException, Unit>> CheckDuplicates(
        TitleId currentTitleId,
        string externalId,
        string provider,
        CancellationToken cancellationToken)
    {
        var title = await titleRepository.GetByExternalId(externalId, provider, cancellationToken);
        return title.Match<Either<TitleException, Unit>>(
            t => t.Id == currentTitleId ? Unit.Default : new TitleAlreadyExistsException(t.Id),
            () => Unit.Default);
    }

    private async Task<Either<TitleException, Title>> UpdateEntity(
        Title title,
        UpdateTitleCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var titleType = TitleType.From(request.TitleType);
            var titleReleaseStatus = TitleReleaseStatus.From(request.TitleReleaseStatus);
            
            var attributes = TitleAttributes.New(
                request.Attributes?.Rating,
                request.Attributes?.BackdropImageUrl,
                request.Attributes?.OriginalLanguage,
                request.Attributes?.ExternalScore,
                request.Attributes?.ExternalScoreCount,
                request.Attributes?.ReleaseDate,
                request.Attributes?.ExternalPopularity,
                request.Attributes?.Runtime,
                request.Attributes?.Episodes,
                request.Attributes?.MediaType,
                request.Attributes?.AverageRuntime,
                request.Attributes?.Aired,
                request.Attributes?.Broadcast,
                request.Attributes?.AlternativeLinks,
                request.Attributes?.SocialLinks,
                request.Attributes?.StreamingLinks,
                request.Attributes?.Relations
            );
                
            title.Update(
                type: titleType,
                provider: request.Provider,
                externalId: request.ExternalId,
                originalTitle: request.OriginalTitle,
                overview: request.Overview,
                titleReleaseStatus: titleReleaseStatus,
                fetchedAt: title.FetchedAt,
                attributes: attributes);
            
            var updatedTitle = await titleRepository.Update(title, cancellationToken);
            await titleRepository.SaveChanges(cancellationToken);
            return updatedTitle;
        }
        catch (Exception exception)
        {
            throw new TitleUnhandledException(title.Id, exception);
        }
    }
}