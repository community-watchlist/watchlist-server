using Application.Common.Helpers.Slugs;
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
    public required FileStream FileStream { get; init; } 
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
            t => CheckDuplicates(t.Id, request.FileName, cancellationToken)
                .BindAsync(x => CreateEntity(t.Id, request, cancellationToken)),
            () => new TitlePosterTitleNotFoundException(TitlePosterId.Empty(), titleId));
    }

    private async Task<Either<TitlePosterException, Unit>> CheckDuplicates(
        TitleId titleId,
        string fileName,
        CancellationToken cancellationToken)
    {
        var titlePoster = await titlePosterRepository.GetByTitleId(titleId, cancellationToken);

        return await titlePoster.MatchAsync(
            tp => new TitlePosterAlreadyExistsException(tp.Id),
            async () =>
            {
                var posterByFileName = await titlePosterRepository.GetByFileName(fileName, cancellationToken);

                return posterByFileName.Match<Either<TitlePosterException, Unit>>(
                    p => new TitlePosterAlreadyExistsException(p.Id),
                    () => Unit.Default);
            });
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
            var filePath = TitlePoster.LocalFilePath + titlePosterId + fileExtension;
            
            var write = new StreamWriter(filePath);
            await request.FileStream.CopyToAsync(write.BaseStream);
            write.FlushAsync();
            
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
            throw new TitlePosterUnhadledException(TitlePosterId.Empty(), exception);
        }
    }
}