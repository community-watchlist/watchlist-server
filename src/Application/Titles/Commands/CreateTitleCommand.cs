using Application.Common.Helpers.Slugs;
using Application.Common.Interfaces.Repositories.Titles;
using Application.Titles.Exceptions;
using Domain.Titles;
using Domain.Titles.Attributes;
using Domain.Titles.Properties;
using LanguageExt;
using MediatR;

namespace Application.Titles.Commands;

public record CreateTitleCommand : IRequest<Either<TitleException, Title>>
{
    public required string TitleType { get; init; }
    public required string Provider { get; init; }
    public required string ExternalId { get; init; }
    public required string OriginalTitle { get; init; }
    public string? Overview { get; init; }
    public string? TitleReleaseStatus { get; init; }
}

public class CreateTitleCommandHandler(
    ITitleRepository titleRepository, 
    ITitlePropertiesRepository titlePropertiesRepository)
    : IRequestHandler<CreateTitleCommand, Either<TitleException, Title>>
{
    public async Task<Either<TitleException, Title>> Handle(
        CreateTitleCommand request,
        CancellationToken cancellationToken)
    {
        var title = await titleRepository.GetByExternalId(
            request.ExternalId,
            request.Provider,
            cancellationToken);

        return await title.MatchAsync(
            t => new TitleAlreadyExistsException(t.Id),
            () => CreateEntity(request, cancellationToken));
    }

    private async Task<string> CreateSlug(string title, CancellationToken cancellationToken)
    {
        var slug = SlugGenerator.Generate(title);
        var titleSlugs = await titlePropertiesRepository.GetAllSlugs(slug, cancellationToken);
        return SlugGenerator.GenerateWithNumber(title, titleSlugs.ToHashSet());
    }
    
    private async Task<Either<TitleException, Title>> CreateEntity(
        CreateTitleCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var titleType = TitleType.From(request.TitleType);
            var titleReleaseStatus = request.TitleReleaseStatus != null
                ? TitleReleaseStatus.From(request.TitleReleaseStatus)
                : null;
            
            var slug = await CreateSlug(request.OriginalTitle, cancellationToken);

            var title = Title.New(
                id: TitleId.New(),
                type: titleType,
                provider: request.Provider,
                externalId: request.ExternalId,
                originalTitle: request.OriginalTitle,
                overview: request.Overview,
                titleReleaseStatus: titleReleaseStatus,
                fetchedAt: null,
                attributes: TitleAttributes.Empty());

            var titleProperties = TitleProperties.New(
                id: TitlePropertiesId.New(),
                titleId: title.Id,
                slug: slug,
                scoreAverage: null,
                scoreCount: null,
                views: null);
            
            var addedTitle = await titleRepository.Add(title, cancellationToken);
            await titlePropertiesRepository.Add(titleProperties, cancellationToken);
            await titleRepository.SaveChanges(cancellationToken);
            return addedTitle;
        }
        catch (Exception exception)
        {
            throw new TitleUnhandledException(TitleId.Empty(), exception);
        }
    }
}