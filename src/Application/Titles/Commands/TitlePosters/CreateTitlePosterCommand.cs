using Application.Common.Interfaces.Repositories.Titles;
using Application.Titles.Exceptions;
using Domain.Titles;
using Domain.Titles.Poster;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Titles.Commands.TitlePosters;

public record CreateTitlePosterCommand : IRequest<Either<TitlePosterException, TitlePoster>>
{
    public required Guid TitleId { get; init; }
    public required Stream FileStream { get; init; } 
    public required string FileName { get; init; } 
}

public class CreateTitlePosterCommandHandler(
    ITitleRepository titleRepository,
    ITitlePosterRepository titlePosterRepository)
    : IRequestHandler<CreateTitlePosterCommand, Either<TitlePosterException, TitlePoster>>
{
    public async Task<Either<TitlePosterException, TitlePoster>> Handle(
        CreateTitlePosterCommand request,
        CancellationToken cancellationToken)
    {
        var titleId = new TitleId(request.TitleId);
        var title = await titleRepository.GetById(titleId, null, cancellationToken);

        return await title.MatchAsync(
            t => CheckDuplicates(t.Id, cancellationToken)
                .BindAsync(x => CreateEntity(t.Id, request, cancellationToken)),
            () => new TitlePosterTitleNotFoundException(TitlePosterId.Empty(), titleId));
    }

    private async Task<Either<TitlePosterException, Unit>> CheckDuplicates(
        TitleId titleId,
        CancellationToken cancellationToken)
    {
        var titlePoster = await titlePosterRepository.GetByTitleId(titleId, cancellationToken);

        return titlePoster.Match<Either<TitlePosterException, Unit>>(
            tp => new TitlePosterAlreadyExistsException(tp.Id),
            () => Unit.Default);
    }
    
    private async Task<Either<TitlePosterException, TitlePoster>> CreateEntity(
        TitleId titleId,
        CreateTitlePosterCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var titlePosterId = TitlePosterId.New();
            var fileExtension = Path.GetExtension(request.FileName);
            var filePath = TitlePoster.LocalFileStoragePath + titlePosterId + fileExtension;
            if (!Directory.Exists(TitlePoster.LocalFileStoragePath))
                Directory.CreateDirectory(TitlePoster.LocalFileStoragePath);
            
            await using var write = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            await request.FileStream.CopyToAsync(write);
            await write.FlushAsync();
            
            var titlePoster = TitlePoster.New(
                titlePosterId,
                titleId,
                request.FileName,
                filePath);
            
            var addedTitlePoster = await titlePosterRepository.Add(titlePoster, cancellationToken);
            await titlePosterRepository.SaveChanges(cancellationToken);
            return addedTitlePoster;
        }
        catch (Exception exception)
        {
            throw new TitlePosterUnhandledException(TitlePosterId.Empty(), exception);
        }
    }
}